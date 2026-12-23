const neutralScale = {
  50: 'var(--vtx-n-50)',
  100: 'var(--vtx-n-100)',
  200: 'var(--vtx-n-200)',
  300: 'var(--vtx-n-300)',
  400: 'var(--vtx-n-400)',
  500: 'var(--vtx-n-500)',
  600: 'var(--vtx-n-600)',
  700: 'var(--vtx-n-700)',
  800: 'var(--vtx-n-800)',
  900: 'var(--vtx-n-900)',
  950: 'var(--vtx-n-950)',
};

/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}', '../vortexComponents.tsx'],
  darkMode: ['class', '[data-theme="dark"]'],
  theme: {
    extend: {
      fontFamily: {
        sans: ["'Plus Jakarta Sans'", '-apple-system', 'BlinkMacSystemFont', 'sans-serif'],
        mono: ["'JetBrains Mono'", 'monospace'],
      },
      colors: {
        // Bridge Legacy Tailwind Scales directly to Vortex Nordic CSS Variables
        slate: neutralScale,
        gray: neutralScale,
        zinc: neutralScale,
        neutral: neutralScale,
        stone: neutralScale,

        // Direct Semantic Vortex Tokens
        vtx: {
          canvas: 'var(--vtx-bgCanvas)',
          surface: 'var(--vtx-bgSurface)',
          elevated: 'var(--vtx-bgElevated)',
          subtle: 'var(--vtx-bgSubtle)',
          primary: 'var(--vtx-textPrimary)',
          secondary: 'var(--vtx-textSecondary)',
          muted: 'var(--vtx-textMuted)',
          accent: 'var(--vtx-accentPrimary)',
          accentFg: 'var(--vtx-accentPrimaryFg)',
          border: 'var(--vtx-borderDefault)',
          borderStrong: 'var(--vtx-borderStrong)',
          ok: 'var(--vtx-semanticOkText)',
          okBg: 'var(--vtx-semanticOkBg)',
          okBorder: 'var(--vtx-semanticOkBorder)',
          warn: 'var(--vtx-semanticWarnText)',
          warnBg: 'var(--vtx-semanticWarnBg)',
          warnBorder: 'var(--vtx-semanticWarnBorder)',
          crit: 'var(--vtx-semanticCritText)',
          critBg: 'var(--vtx-semanticCritBg)',
          critBorder: 'var(--vtx-semanticCritBorder)',
          cryo: 'var(--vtx-semanticCryoText)',
          cryoBg: 'var(--vtx-semanticCryoBg)',
          cryoBorder: 'var(--vtx-semanticCryoBorder)',
        },

        // Escala Oficial Pino Fiordo (Vortex Nordic Authority - Primary Accent)
        brand: {
          50: '#F0F9F9',
          100: '#D8F0F0',
          200: '#B4E1E2',
          300: '#83C9CC',
          400: '#4FA8AD',
          500: '#2E858A',
          600: '#1D6B70',
          700: '#0F5257',
          800: '#0C4145',
          900: '#093336',
          950: '#051E20',
        },
        // Escala Pizarra Glaciar & Grafito (Vortex Nordic Neutral)
        nordic: {
          50: '#F5F8F9',
          100: '#EDF1F2',
          200: '#E3EAEB',
          300: '#CBD6D9',
          400: '#8FA5AD',
          500: '#6A808A',
          600: '#3E525B',
          700: '#252C34',
          800: '#1B2026',
          900: '#14181C',
          950: '#0E1114',
        },
        // Escala Acero Ártico & Cadena de Frío (Vortex Nordic Cryo)
        cryo: {
          50: '#F0F8FC',
          100: '#E6F4F9',
          200: '#C3E5F3',
          300: '#7CC4E0',
          400: '#389DC7',
          500: '#0369A1',
          600: '#0E5A7A',
          700: '#0B4660',
          800: '#183344',
          900: '#121E26',
          950: '#0A1217',
        },
      },
    },
  },
  plugins: [],
};
