export type CrossBorderTabId =
  | 'pedimentos_aduanales'
  | 'fracciones_arancelarias'
  | 'facturas_comercio_exterior'
  | 'intercambio_cajas'
  | 'agencias_aduanales'
  | 'cuentas_cobrar_usd';

export interface CompanyOption {
  value: string;
  label: string;
}

export interface CrossBorderAndForeignTradeViewProps {
  companyId?: number;
}
