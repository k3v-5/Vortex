import React from 'react';

export type CanonicalDomain =
  | 'Fleet'
  | 'Workshop'
  | 'Billing'
  | 'Fuel'
  | 'Payroll'
  | 'Treasury'
  | 'Commercial'
  | 'Master'
  | 'Executive';

export type CanonicalFunctionalType =
  | 'Browser'
  | 'Lookup'
  | 'Management'
  | 'Report'
  | 'Dashboard'
  | 'Process';

export interface CanonicalScreenMetadata {
  key: string;
  standardName: string;
  domain: CanonicalDomain;
  type: CanonicalFunctionalType;
  legacyScreen?: string;
  storedProcedure?: string;
  standardStoredProcedure?: string;
  legacyStoredProcedure?: string;
  friendlyPath?: string;
  component?: React.ComponentType<any>;
  componentProps?: Record<string, any>;
  aliases?: string[];
}

export interface ScreenResolutionResult {
  key: string;
  standardName: string;
  domain: CanonicalDomain;
  type: CanonicalFunctionalType;
  component: React.ComponentType<any> | null;
  props?: Record<string, any>;
  isDynamicFallback: boolean;
}
