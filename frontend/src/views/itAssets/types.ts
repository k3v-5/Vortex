export type ItAssetsTabId =
  | 'equipos_computo'
  | 'perifericos_accesorios'
  | 'responsivas_asignaciones'
  | 'accesorios_vehiculares'
  | 'facturacion_activos'
  | 'boveda_tokens';

export interface ItAssetsManagementViewProps {
  companyId?: number;
}
