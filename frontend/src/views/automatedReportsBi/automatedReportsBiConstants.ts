import {
  CalendarClock,
  FileText,
  BarChart3,
  Send,
  BrainCircuit,
  Sliders,
} from 'lucide-react';

export const AUTOMATED_REPORTS_BI_TABS = [
  { id: 'schedules', label: 'Programación Recurrente', icon: CalendarClock },
  { id: 'async', label: 'Cola de Reportes Pesados', icon: FileText },
  { id: 'dashboards', label: 'Tableros y Gráficas', icon: BarChart3 },
  { id: 'metrics', label: 'Catálogo de Métricas BI', icon: Sliders },
  { id: 'outbox', label: 'Bandeja de Notificaciones', icon: Send },
  { id: 'insights', label: 'Analítica e Inteligencia de Negocio', icon: BrainCircuit },
];
