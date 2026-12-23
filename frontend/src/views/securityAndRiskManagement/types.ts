export const statusFilterOptions = [
  { value: 'ALL', label: 'Todos los estatus' },
  { value: 'REPORTADO', label: 'REPORTADO' },
  { value: 'EN_TRAMITE', label: 'EN TRÁMITE' },
  { value: 'INDEMNIZADO', label: 'INDEMNIZADO' },
  { value: 'CERRADO', label: 'CERRADO' },
];

export const incidentTypeOptions = [
  { value: 'COLISION_ALCANCE', label: 'COLISIÓN ALCANCE' },
  { value: 'VOLCADURA', label: 'VOLCADURA' },
  { value: 'SALIDA_CAMINO', label: 'SALIDA DE CAMINO' },
  { value: 'ROBO_TOTAL', label: 'ROBO TOTAL' },
  { value: 'INCENDIO', label: 'INCENDIO' },
];

export const severityOptions = [
  { value: 'BAJO', label: 'BAJO' },
  { value: 'MEDIO', label: 'MEDIO' },
  { value: 'ALTO', label: 'ALTO' },
  { value: 'FATAL', label: 'FATAL' },
];

export const companyAtFaultOptions = [
  { value: 'YES', label: 'SÍ (Operador Responsable)' },
  { value: 'NO', label: 'NO (Tercero Responsable)' },
];

export const claimStatusOptions = [
  { value: 'REPORTADO', label: 'REPORTADO' },
  { value: 'EN_TRAMITE', label: 'EN TRÁMITE' },
  { value: 'INDEMNIZADO', label: 'INDEMNIZADO' },
  { value: 'CERRADO', label: 'CERRADO' },
];

export const equipmentStatusOptions = [
  { value: 'EN_REPARACION_TALLER', label: 'EN REPARACIÓN TALLER' },
  { value: 'DISPONIBLE_EN_PATIO', label: 'DISPONIBLE EN PATIO' },
  { value: 'DETENIDO_CORRALON', label: 'DETENIDO EN CORRALÓN' },
  { value: 'PERDIDA_TOTAL', label: 'PÉRDIDA TOTAL' },
];

export const nightTravelOptions = [
  { value: 'YES', label: 'SÍ (22:00 - 05:00 hrs)' },
  { value: 'NO', label: 'NO (Diurno)' },
];

export const escortTypeOptions = [
  { value: 'SATELITAL_DEDICADA', label: 'SATELITAL DEDICADA' },
  { value: 'PATRULLA_ARMADA', label: 'PATRULLA ARMADA FÍSICA' },
  { value: 'CONVOY_DUAL', label: 'CONVOY DUAL (Armada + Satelital)' },
];

export const highRiskCorridorOptions = [
  { value: 'Arco Norte / San Martin Texmelucan', label: 'Arco Norte / San Martín Texmelucan' },
  { value: 'Puebla - Esperanza - Orizaba', label: 'Puebla - Esperanza - Orizaba' },
  { value: 'Guanajuato / Celaya - Salamanca', label: 'Guanajuato / Celaya - Salamanca' },
  { value: 'Circuito Exterior Mexiquense', label: 'Circuito Exterior Mexiquense' },
];

export const triggerReasonOptions = [
  { value: 'JAMMER_GPS_DETECTADO', label: 'JAMMER GPS DETECTADO (Interferencia)' },
  { value: 'BOTON_PANICO_SOS', label: 'BOTÓN DE PÁNICO SOS ACTIVADO POR OPERADOR' },
  { value: 'ASALTO_EN_CURSO', label: 'ASALTO CONFIRMADO EN CURSO' },
  { value: 'MANDATO_C5_AUTORIDAD', label: 'MANDATO OFICIAL C5 / GUARDIA NACIONAL' },
];

export const executionTypeOptions = [
  { value: 'INMEDIATO_PANICO', label: 'INMEDIATO POR PÁNICO' },
  { value: 'PROGRAMADO_SEGURO', label: 'SEGURO AL DETENERSE (< 30 km/h)' },
];
