export type BillingReconciliationTabId =
  | 'facturas_master'
  | 'carga_xml_cfdi'
  | 'doctos_pendientes'
  | 'conciliacion_pagos'
  | 'notas_cargo'
  | 'frecuencia_config';

export interface AdvancedBillingMasterReconciliationViewProps {
  companyId?: number;
}
