import React from 'react';
import {
  CanonicalDomain,
  CanonicalFunctionalType,
  CanonicalScreenMetadata,
  ScreenResolutionResult,
} from '../types/screen-registry';
import { DynamicBrowserGrid } from '../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../components/modular/LookupPicker';
import { CORE_SCREENS } from './coreScreens';
export { CORE_SCREENS };

export const CANONICAL_SCREEN_REGEX =
  /^(Fleet|Workshop|Billing|Fuel|Payroll|Treasury|Commercial|Master|Executive)\.([A-Za-z0-9]+)(Browser|Lookup|Management|Report|Dashboard|Process)$/;

export const CANONICAL_DOMAINS: readonly CanonicalDomain[] = [
  'Fleet',
  'Workshop',
  'Billing',
  'Fuel',
  'Payroll',
  'Treasury',
  'Commercial',
  'Master',
  'Executive',
] as const;

export const CANONICAL_FUNCTIONAL_TYPES: readonly CanonicalFunctionalType[] = [
  'Browser',
  'Lookup',
  'Management',
  'Report',
  'Dashboard',
  'Process',
] as const;

const screensByStandardName = new Map<string, CanonicalScreenMetadata>();
const screensByKey = new Map<string, CanonicalScreenMetadata>();
const aliasToStandardName = new Map<string, string>();

export function toKebabCase(input: string): string {
  if (!input) return '';
  return input
    .replace(/[_\s]+/g, '-')
    .replace(/([A-Z]+)([A-Z][a-z])/g, '$1-$2')
    .replace(/([a-z0-9])([A-Z])/g, '$1-$2')
    .toLowerCase();
}

export function normalizeScreenIdentifier(identifier: string): string {
  if (!identifier) return '';
  let clean = identifier.trim().replace(/^[/\\]+/, '');
  try {
    clean = decodeURIComponent(clean);
  } catch {

  }
  const queryIdx = clean.indexOf('?');
  if (queryIdx >= 0) clean = clean.slice(0, queryIdx);
  const hashIdx = clean.indexOf('#');
  if (hashIdx >= 0) clean = clean.slice(0, hashIdx);
  clean = clean.replace(/[/\\]+$/, '');
  if (clean.toLowerCase().endsWith('.aspx')) {
    clean = clean.slice(0, -5);
  } else if (clean.toLowerCase().endsWith('.ascx')) {
    clean = clean.slice(0, -5);
  }
  return clean;
}

export function isCanonicalStandardName(name: string): boolean {
  return CANONICAL_SCREEN_REGEX.test(name.trim());
}

export function registerCanonicalScreen(metadata: CanonicalScreenMetadata): void {
  const stdNameKey = metadata.standardName.toLowerCase();
  const primaryKey = metadata.key.toLowerCase();

  screensByStandardName.set(stdNameKey, metadata);
  screensByKey.set(primaryKey, metadata);
  aliasToStandardName.set(primaryKey, metadata.standardName);

  if (metadata.legacyScreen) {
    const rawLegacy = metadata.legacyScreen.trim();
    aliasToStandardName.set(rawLegacy.toLowerCase(), metadata.standardName);

    const normLegacy = normalizeScreenIdentifier(rawLegacy);
    aliasToStandardName.set(normLegacy.toLowerCase(), metadata.standardName);

    const kebabLegacy = toKebabCase(normLegacy);
    aliasToStandardName.set(kebabLegacy.toLowerCase(), metadata.standardName);
  }

  if (metadata.aliases) {
    for (const alias of metadata.aliases) {
      registerScreenAlias(alias, metadata.standardName);
    }
  }

  if (metadata.storedProcedure) {
    aliasToStandardName.set(metadata.storedProcedure.toLowerCase(), metadata.standardName);
  }
  if (metadata.standardStoredProcedure) {
    aliasToStandardName.set(metadata.standardStoredProcedure.toLowerCase(), metadata.standardName);
  }
  if (metadata.legacyStoredProcedure &&
      metadata.legacyStoredProcedure.toLowerCase() !== 'desconocido' &&
      !metadata.legacyStoredProcedure.includes('*')) {
    aliasToStandardName.set(metadata.legacyStoredProcedure.toLowerCase(), metadata.standardName);
  }
}

export function registerScreenAlias(alias: string, targetStandardNameOrKey: string): void {
  if (!alias || !targetStandardNameOrKey) return;
  const cleanAlias = alias.trim().toLowerCase();
  aliasToStandardName.set(cleanAlias, targetStandardNameOrKey);

  const normalized = normalizeScreenIdentifier(alias).toLowerCase();
  aliasToStandardName.set(normalized, targetStandardNameOrKey);

  const kebab = toKebabCase(normalized).toLowerCase();
  aliasToStandardName.set(kebab, targetStandardNameOrKey);
}

export function getAllRegisteredScreens(): CanonicalScreenMetadata[] {
  return Array.from(screensByStandardName.values());
}

export function resolveScreen(input: string): ScreenResolutionResult | null {
  if (!input || !input.trim()) return null;

  const raw = input.trim();
  const lower = raw.toLowerCase();
  const normalized = normalizeScreenIdentifier(raw);
  const normalizedLower = normalized.toLowerCase();
  const kebab = toKebabCase(normalized).toLowerCase();

  let metadata =
    screensByStandardName.get(lower) ||
    screensByStandardName.get(normalizedLower);

  if (!metadata) {
    metadata =
      screensByKey.get(lower) ||
      screensByKey.get(normalizedLower) ||
      screensByKey.get(kebab);
  }

  if (!metadata) {
    const target =
      aliasToStandardName.get(lower) ||
      aliasToStandardName.get(normalizedLower) ||
      aliasToStandardName.get(kebab);

    if (target) {
      metadata =
        screensByStandardName.get(target.toLowerCase()) ||
        screensByKey.get(target.toLowerCase());
    }
  }

  if (metadata) {
    let component = metadata.component || null;
    let props = metadata.componentProps || {};
    let isDynamicFallback = false;

    if (!component) {
      if (metadata.type === 'Browser' || metadata.type === 'Report') {
        component = DynamicBrowserGrid as unknown as React.ComponentType<any>;
        props = { browserKey: metadata.key, ...props };
        isDynamicFallback = true;
      } else if (metadata.type === 'Lookup') {
        component = LookupPicker as unknown as React.ComponentType<any>;
        props = { lookupKey: metadata.key, onSelect: () => {}, ...props };
        isDynamicFallback = true;
      }
    }

    return {
      key: metadata.key,
      standardName: metadata.standardName,
      domain: metadata.domain,
      type: metadata.type,
      component,
      props,
      isDynamicFallback,
    };
  }

  const regexMatch = raw.match(CANONICAL_SCREEN_REGEX);
  if (regexMatch) {
    const domain = regexMatch[1] as CanonicalDomain;
    const entity = regexMatch[2];
    const type = regexMatch[3] as CanonicalFunctionalType;
    const key = toKebabCase(entity);

    let component: React.ComponentType<any> | null = null;
    let props: Record<string, any> = {};

    if (type === 'Browser' || type === 'Report') {
      component = DynamicBrowserGrid as unknown as React.ComponentType<any>;
      props = { browserKey: key };
    } else if (type === 'Lookup') {
      component = LookupPicker as unknown as React.ComponentType<any>;
      props = { lookupKey: key, onSelect: () => {} };
    }

    return {
      key,
      standardName: raw,
      domain,
      type,
      component,
      props,
      isDynamicFallback: true,
    };
  }

  return null;
}


for (const screen of CORE_SCREENS) {
  registerCanonicalScreen(screen);
}
