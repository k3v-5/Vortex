import {
  Share2,
  RotateCcw,
  Users,
  CreditCard,
  GraduationCap,
  Truck,
} from 'lucide-react';

export const COMMERCIAL_CHANNELS_TABS = [
  { id: 'canales_venta', label: 'Canales Comerciales', icon: Share2, badge: 'Venta' },
  { id: 'devoluciones', label: 'Motivos de Devolución', icon: RotateCcw, badge: 'Calidad' },
  { id: 'ejecutivos_agentes', label: 'Ejecutivos & Comisionistas', icon: Users, badge: 'Cuentas' },
  { id: 'remesas', label: 'Remesas Operativas', icon: Truck, badge: 'Custodia' },
  { id: 'tarjetas_combustible', label: 'Tarjetas & Kilómetros', icon: CreditCard, badge: 'Diésel' },
  { id: 'capacitacion_escuelita', label: 'Academia & Desempeño', icon: GraduationCap, badge: 'Operadores' }
];
