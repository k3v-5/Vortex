import { ProcurementPurchaseOrderDto } from '../../types/modular-engine';
import { useProcurementOrderColumns } from './procurementOrderColumns';
import { useProcurementPaymentColumns } from './procurementPaymentColumns';

interface ProcurementColumnsProps {
  onOpenApproval: (order: ProcurementPurchaseOrderDto) => void;
  onConfirmPayment: (paymentId: number) => void;
}

export const useProcurementColumns = ({
  onOpenApproval,
  onConfirmPayment,
}: ProcurementColumnsProps) => {
  const { orderColumns, invoiceColumns } = useProcurementOrderColumns({
    onOpenApproval,
  });

  const { paymentColumns, priceListColumns, warrantyColumns } = useProcurementPaymentColumns({
    onConfirmPayment,
  });

  return {
    orderColumns,
    invoiceColumns,
    paymentColumns,
    priceListColumns,
    warrantyColumns,
  };
};
