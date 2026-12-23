export type BillingAndSatPaymentTab =
  | 'notas'
  | 'conceptos'
  | 'formas_pago'
  | 'politicas_clientes'
  | 'cancelaciones'
  | 'complementos';

export interface BillingAndSatPaymentViewProps {
  companyId?: number;
}
