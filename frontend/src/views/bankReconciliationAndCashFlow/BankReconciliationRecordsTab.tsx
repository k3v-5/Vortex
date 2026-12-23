import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { BankReconciliationRecordItem } from '../../types/modular-engine';
import { createRecordColumns } from './bankReconciliationColumns';

interface BankReconciliationRecordsTabProps {
  tokens: any;
  records: BankReconciliationRecordItem[];
  onDetail: (rec: BankReconciliationRecordItem) => void;
  onAutoMatch: (id: number) => void;
  onClose: (rec: BankReconciliationRecordItem) => void;
}

export const BankReconciliationRecordsTab: React.FC<BankReconciliationRecordsTabProps> = ({
  tokens,
  records,
  onDetail,
  onAutoMatch,
  onClose,
}) => {
  const columns = createRecordColumns(tokens, onDetail, onAutoMatch, onClose);

  return (
    <div className="space-y-4">
      <VortexDataTable<BankReconciliationRecordItem>
        tokens={tokens}
        data={records}
        rowKey="id"
        emptyMessage="No existen expedientes de conciliación bancaria registrados para esta empresa."
        columns={columns}
      />
    </div>
  );
};
