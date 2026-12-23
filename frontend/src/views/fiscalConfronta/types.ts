export type FiscalConfrontaTabId =
  | 'confronta'
  | 'cedulas'
  | 'ajuste-anual'
  | 'layouts'
  | 'conceptos'
  | 'xml-audit';

export interface FiscalConfrontaViewProps {
  companyId?: number;
}
