import { Navigation } from 'lucide-react';
import {
  FleetLiveSummary,
  VehiclePositionFixItem,
  GeofenceItem,
  TelemetryAlertEventItem,
  CreateGeofencePayload,
} from '../../types/modular-engine';

export type TelemetryTabType = 'monitor' | 'geocercas' | 'alertas';

export interface TelemetryTabConfig {
  id: TelemetryTabType;
  label: string;
  icon: typeof Navigation;
}

export interface StatusMessage {
  text: string;
  type: 'success' | 'error';
}

export const GEOFENCE_CATEGORIES = [
  { value: 'PATIO_PROPIO', label: 'Patio / Terminal Propia' },
  { value: 'PLANTA_CLIENTE', label: 'Planta de Cliente' },
  { value: 'CASETA_PEAJE', label: 'Caseta de Peaje' },
  { value: 'ZONA_RIESGO', label: 'Zona de Alto Riesgo' },
  { value: 'TALLER', label: 'Taller de Mantenimiento' },
];

export const INITIAL_GEOFENCE_PAYLOAD: CreateGeofencePayload = {
  geofenceCode: '',
  name: '',
  geofenceType: 'CIRCULAR',
  centerLatitude: 25.6866,
  centerLongitude: -100.3161,
  radiusMeters: 500,
  category: 'PATIO_PROPIO',
  speedLimitKmH: 20,
  alertOnEntry: true,
  alertOnExit: true,
};

export type {
  FleetLiveSummary,
  VehiclePositionFixItem,
  GeofenceItem,
  TelemetryAlertEventItem,
  CreateGeofencePayload,
};
