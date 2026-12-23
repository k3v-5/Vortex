export interface BillingViewProps {
  companyId?: number;
}

export type BillingStatusFilter = 'TODAS' | 'BORRADOR' | 'TIMBRADO' | 'CANCELADO' | 'CON_CP';

export interface BillingInvoiceItemForm {
  itemCode: string;
  itemDesc: string;
  itemQty: string;
  itemPrice: string;
  itemTaxRate: string;
  itemRetRate: string;
}

export interface BillingCancelForm {
  motive: '01' | '02' | '03' | '04';
  folioSustitucion: string;
}
