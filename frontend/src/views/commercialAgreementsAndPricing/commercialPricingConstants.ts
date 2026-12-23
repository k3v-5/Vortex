import {
  Calculator,
  FileText,
  DollarSign,
  Building2,
  Layers,
  Settings,
} from 'lucide-react';

export const PRICING_TABS_CONFIG = [
  { id: 'cotizador_simulador', label: 'Cotizador & Simulación', icon: Calculator },
  { id: 'cotizaciones_activas', label: 'Monitor de Cotizaciones', icon: FileText },
  { id: 'convenios_comerciales', label: 'Convenios Maestros', icon: Building2 },
  { id: 'tramos_rutas', label: 'Rutas & Tarifas Pactadas', icon: Layers },
  { id: 'matriz_km_tarifas', label: 'Matriz Tarifaria / KM', icon: DollarSign },
  { id: 'tarifario_maniobras', label: 'Cuotas de Maniobras', icon: Settings },
];
