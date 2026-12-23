export type VortexColorMode = 'light' | 'dark';

export interface VortexTonalShade {
  step: string;
  hex: string;
  fg: string;
  activeToken?: string;
}

export interface VortexTonalScale {
  id: string;
  name: string;
  desc: string;
  shades: VortexTonalShade[];
}

export interface VortexThemeTokens {
  modeName: string;
  bgCanvas: string;
  bgSurface: string;
  bgElevated: string;
  bgSubtle: string;
  textPrimary: string;
  textSecondary: string;
  textMuted: string;
  accentPrimary: string;
  accentPrimaryFg: string;
  accentSecondary: string;
  borderDefault: string;
  borderStrong: string;
  semanticOkBg: string;
  semanticOkText: string;
  semanticOkBorder: string;
  semanticWarnBg: string;
  semanticWarnText: string;
  semanticWarnBorder: string;
  semanticCritBg: string;
  semanticCritText: string;
  semanticCritBorder: string;
  semanticCryoBg: string;
  semanticCryoText: string;
  semanticCryoBorder: string;
}

export interface VortexThemeDefinition {
  id: string;
  key: 'NORDIC';
  name: string;
  shortName: string;
  badge: string;
  family: string;
  inspiration: string;
  personality: string;
  fontHeading: string;
  fontBody: string;
  fontMono: string;
  tonalScales: VortexTonalScale[];
  light: VortexThemeTokens;
  dark: VortexThemeTokens;
}

export interface VortexRbacRole {
  id: string;
  code: string;
  label: string;
  shortLabel: string;
  permissions: string[];
}

export interface VortexChildReport {
  tone?: 'crit' | 'warn' | 'cryo' | 'ok';
  summaryBadge?: string;
  tooltip?: string;
  quickActionLabel?: string | null;
  onQuickAction?: (() => void) | null;
}

export const RBAC_ROLES: Record<string, VortexRbacRole> = {
  DIRECTOR_ALL: {
    id: 'DIRECTOR_ALL',
    code: 'ADM-01',
    label: 'Director Operaciones (Full)',
    shortLabel: 'Admin Total',
    permissions: [
      'VIEW',
      'TELEMETRY_WRITE',
      'INTERLOCK_EXEC',
      'BULK_REVERSIBLE',
      'PURGE_CRYPTO',
      'BI_FORMULA_CREATE',
      'LAYOUT_ORGANIZE',
    ],
  },
  DISPATCH_OPS: {
    id: 'DISPATCH_OPS',
    code: 'OPS-02',
    label: 'Despachador Torre (Operativo)',
    shortLabel: 'Operador Torre',
    permissions: ['VIEW', 'TELEMETRY_WRITE', 'BULK_REVERSIBLE', 'LAYOUT_ORGANIZE'],
  },
  AUDITOR_SAT: {
    id: 'AUDITOR_SAT',
    code: 'AUD-03',
    label: 'Auditor Fiscal / COFEPRIS (Lectura)',
    shortLabel: 'Auditor (Lectura)',
    permissions: ['VIEW', 'BI_FORMULA_CREATE'],
  },
};

export const VORTEX_NORDIC_THEME: VortexThemeDefinition = {
  id: 'VTX-SYS-06',
  key: 'NORDIC',
  name: 'Vortex Nordic Authority',
  shortName: 'Nordic Authority',
  badge: 'FIORDO & CRIOGENIA',
  family: 'High-Trust Telemetry & Cryogenic Fleet Architecture',
  inspiration: 'Einride Saga · Maersk Spot · Polestar UI',
  personality: 'Frío clínico, precisión marítima/criogénica y serenidad visual para monitoreo 24/7.',
  fontHeading: "'Plus Jakarta Sans', -apple-system, BlinkMacSystemFont, sans-serif",
  fontBody: "'Plus Jakarta Sans', -apple-system, BlinkMacSystemFont, sans-serif",
  fontMono: "'JetBrains Mono', monospace",
  tonalScales: [
    {
      id: 'nordic-primary',
      name: 'Pino Fiordo (Primary Accent Scale)',
      desc: 'Escala principal de autoridad operativa, foco interactivo y navegación.',
      shades: [
        { step: '50', hex: '#F0F9F9', fg: '#0B161B' },
        { step: '100', hex: '#D8F0F0', fg: '#0B161B' },
        { step: '200', hex: '#B4E1E2', fg: '#0B161B' },
        { step: '300', hex: '#83C9CC', fg: '#0B161B' },
        { step: '400', hex: '#4FA8AD', fg: '#0B161B' },
        { step: '500', hex: '#2E858A', fg: '#FFFFFF' },
        { step: '600', hex: '#1D6B70', fg: '#FFFFFF' },
        { step: '700', hex: '#0F5257', fg: '#FFFFFF', activeToken: 'Light Accent' },
        { step: '800', hex: '#0C4145', fg: '#FFFFFF' },
        { step: '900', hex: '#093336', fg: '#FFFFFF' },
        { step: '950', hex: '#051E20', fg: '#FFFFFF' },
      ],
    },
    {
      id: 'nordic-neutral',
      name: 'Pizarra Glaciar & Grafito (Neutral Architecture Scale)',
      desc: 'Escala de superficies, lienzos minerales, bordes ortogonales y tipografía.',
      shades: [
        { step: '50', hex: '#F5F8F9', fg: '#0B161B', activeToken: 'Light Elevated' },
        { step: '100', hex: '#EDF1F2', fg: '#0B161B', activeToken: 'Light Canvas' },
        { step: '200', hex: '#E3EAEB', fg: '#0B161B', activeToken: 'Light Subtle' },
        { step: '300', hex: '#CBD6D9', fg: '#0B161B', activeToken: 'Light Border' },
        { step: '400', hex: '#8FA5AD', fg: '#0B161B' },
        { step: '500', hex: '#6A808A', fg: '#FFFFFF' },
        { step: '600', hex: '#3E525B', fg: '#FFFFFF' },
        { step: '700', hex: '#252C34', fg: '#FFFFFF', activeToken: 'Dark Border' },
        { step: '800', hex: '#1B2026', fg: '#FFFFFF', activeToken: 'Dark Elevated' },
        { step: '900', hex: '#14181C', fg: '#FFFFFF', activeToken: 'Dark Surface' },
        { step: '950', hex: '#0E1114', fg: '#FFFFFF', activeToken: 'Dark Canvas' },
      ],
    },
    {
      id: 'nordic-cryo',
      name: 'Acero Ártico & Cadena de Frío (Cryo / Secondary Scale)',
      desc: 'Tonalidades para telemetría termográfica (-20°C a -70°C), enlaces y series BI.',
      shades: [
        { step: '50', hex: '#F0F8FC', fg: '#0B161B' },
        { step: '100', hex: '#E6F4F9', fg: '#0E5A7A', activeToken: 'Cryo Bg' },
        { step: '200', hex: '#C3E5F3', fg: '#0E5A7A' },
        { step: '300', hex: '#7CC4E0', fg: '#0B161B', activeToken: 'Cryo Border' },
        { step: '400', hex: '#389DC7', fg: '#FFFFFF' },
        { step: '500', hex: '#0369A1', fg: '#FFFFFF', activeToken: 'Secondary' },
        { step: '600', hex: '#0E5A7A', fg: '#FFFFFF', activeToken: 'Cryo Text' },
        { step: '700', hex: '#0B4660', fg: '#FFFFFF' },
        { step: '800', hex: '#183344', fg: '#7AB0C7' },
        { step: '900', hex: '#121E26', fg: '#7AB0C7', activeToken: 'Dark Cryo Bg' },
        { step: '950', hex: '#0A1217', fg: '#7AB0C7' },
      ],
    },
  ],
  light: {
    modeName: 'Nordic Glacier (Light Mode)',
    bgCanvas: '#EDF1F2',
    bgSurface: '#FFFFFF',
    bgElevated: '#F5F8F9',
    bgSubtle: '#E3EAEB',
    textPrimary: '#0B161B',
    textSecondary: '#3E525B',
    textMuted: '#6A808A',
    accentPrimary: '#0F5257',
    accentPrimaryFg: '#FFFFFF',
    accentSecondary: '#0369A1',
    borderDefault: '#CBD6D9',
    borderStrong: '#8FA5AD',
    semanticOkBg: '#E6F6F2',
    semanticOkText: '#0B6E4F',
    semanticOkBorder: '#79C7AF',
    semanticWarnBg: '#FEF5E7',
    semanticWarnText: '#9A5B06',
    semanticWarnBorder: '#F3C078',
    semanticCritBg: '#FDECEC',
    semanticCritText: '#A82020',
    semanticCritBorder: '#EDA2A2',
    semanticCryoBg: '#E6F4F9',
    semanticCryoText: '#0E5A7A',
    semanticCryoBorder: '#7CC4E0',
  },
  dark: {
    modeName: 'Nordic Graphite Executive (Dark Mode)',
    bgCanvas: '#0E1114',
    bgSurface: '#14181C',
    bgElevated: '#1B2026',
    bgSubtle: '#222830',
    textPrimary: '#E6EAEE',
    textSecondary: '#9BA5B0',
    textMuted: '#68737E',
    accentPrimary: '#2E6F73',
    accentPrimaryFg: '#F4F7F8',
    accentSecondary: '#4A7491',
    borderDefault: '#252C34',
    borderStrong: '#38424E',
    semanticOkBg: '#12211D',
    semanticOkText: '#68B398',
    semanticOkBorder: '#244A3D',
    semanticWarnBg: '#241D12',
    semanticWarnText: '#D4A056',
    semanticWarnBorder: '#4D3B20',
    semanticCritBg: '#261517',
    semanticCritText: '#D47A7A',
    semanticCritBorder: '#52292D',
    semanticCryoBg: '#121E26',
    semanticCryoText: '#7AB0C7',
    semanticCryoBorder: '#243F52',
  },
};

export const VORTEX_PALETTE_SPEC = [
  {
    groupCode: 'GRP-01',
    groupTitle: 'Superficies Arquitectónicas & Lienzos (Canvas / Surface)',
    groupDesc: 'Jerarquía de elevación sin sombras artificiales para lectura prolongada en torre de control.',
    tokens: [
      { key: 'bgCanvas' as const, cssVar: '--vtx-bg-canvas', name: 'Canvas Principal', role: 'Fondo general de la aplicación', contrast: 'Base 100%' },
      { key: 'bgSurface' as const, cssVar: '--vtx-bg-surface', name: 'Superficie Primaria', role: 'Tarjetas, tablas, navbar y contenedores', contrast: 'Elevación +1' },
      { key: 'bgElevated' as const, cssVar: '--vtx-bg-elevated', name: 'Superficie Elevada', role: 'Cabeceras de bloque, inputs y sub-paneles', contrast: 'Elevación +2' },
      { key: 'bgSubtle' as const, cssVar: '--vtx-bg-subtle', name: 'Superficie Sutil', role: 'Píldoras inactivas, pistas de progreso y divisores', contrast: 'Elevación +3' },
    ],
  },
  {
    groupCode: 'GRP-02',
    groupTitle: 'Tipografía, Tinta & Bordes Estructurales (Ink & Geometry)',
    groupDesc: 'Contraste calibrado WCAG AAA/AA sobre superficies claras y grafito ejecutivo.',
    tokens: [
      { key: 'textPrimary' as const, cssVar: '--vtx-text-primary', name: 'Texto Primario', role: 'Cifras clave, títulos, folios y datos críticos', contrast: '15.4:1 AAA' },
      { key: 'textSecondary' as const, cssVar: '--vtx-text-secondary', name: 'Texto Secundario', role: 'Etiquetas descriptivas, corredores y subtítulos', contrast: '7.2:1 AAA' },
      { key: 'textMuted' as const, cssVar: '--vtx-text-muted', name: 'Texto Técnico Muted', role: 'Códigos, marcas de tiempo y metadatos', contrast: '4.6:1 AA' },
      { key: 'borderDefault' as const, cssVar: '--vtx-border-default', name: 'Borde Retícula 1px', role: 'División ortogonal estándar de contenedores', contrast: '1px Solid' },
      { key: 'borderStrong' as const, cssVar: '--vtx-border-strong', name: 'Borde de Énfasis', role: 'Foco activo, cabeceras fijas y modales', contrast: '1.5px Solid' },
    ],
  },
  {
    groupCode: 'GRP-03',
    groupTitle: 'Acentos de Autoridad & Telemetría Semántica (Cryo / SLA / WIM)',
    groupDesc: 'Colores funcionales desaturados que nunca dependen solo del matiz ([CÓDIGO] + Icono + Color).',
    tokens: [
      { key: 'accentPrimary' as const, cssVar: '--vtx-accent-primary', name: 'Acento Primario de Autoridad', role: 'Acciones principales, foco activo y navegación', contrast: '8.1:1 AAA' },
      { key: 'accentSecondary' as const, cssVar: '--vtx-accent-secondary', name: 'Acento Secundario Técnico', role: 'Enlaces técnicos, series secundarias y soporte', contrast: '5.8:1 AA' },
      { key: 'semanticCryoText' as const, bgKey: 'semanticCryoBg' as const, borderKey: 'semanticCryoBorder' as const, cssVar: '--vtx-semantic-cryo', name: 'Cryo Lock (-20°C a -70°C)', role: 'Cadena de frío nominal y telemetría activa', contrast: 'Cryo Pair' },
      { key: 'semanticOkText' as const, bgKey: 'semanticOkBg' as const, borderKey: 'semanticOkBorder' as const, cssVar: '--vtx-semantic-ok', name: 'Nominal / Timbrado OK', role: 'Cumplimiento SLA, EBITDA positivo y CFDI válido', contrast: 'OK Pair' },
      { key: 'semanticWarnText' as const, bgKey: 'semanticWarnBg' as const, borderKey: 'semanticWarnBorder' as const, cssVar: '--vtx-semantic-warn', name: 'Advertencia SLA / Señal', role: 'Excursión térmica preventiva o señal satelital antigua', contrast: 'Warn Pair' },
      { key: 'semanticCritText' as const, bgKey: 'semanticCritBg' as const, borderKey: 'semanticCritBorder' as const, cssVar: '--vtx-semantic-crit', name: 'Crítico NOM-012 / Interlock', role: 'Sobrepeso por eje, paro de motor o retención aduanal', contrast: 'Crit Pair' },
    ],
  },
];

export function copyTextToClipboard(text: string): void {
  try {
    const textarea = document.createElement('textarea');
    textarea.value = text;
    textarea.style.position = 'fixed';
    textarea.style.opacity = '0';
    document.body.appendChild(textarea);
    textarea.select();
    document.execCommand('copy');
    document.body.removeChild(textarea);
  } catch {
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(text).catch(() => {});
    }
  }
}
