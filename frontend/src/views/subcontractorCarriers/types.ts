export interface SubcontractorCarriersViewProps {
  companyId?: number;
}

export type SubcontractorCarrierTabId =
  | 'padron'
  | 'asignacion'
  | 'convenios'
  | 'anticipos'
  | 'conciliacion';

export const formatCurrency = (val: number | undefined | null): string => {
  if (val === undefined || val === null) return '$0.00';
  return `$${val.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
};
