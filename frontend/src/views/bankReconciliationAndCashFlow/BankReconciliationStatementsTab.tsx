import React from 'react';
import { Search } from 'lucide-react';
import { VortexInput, VortexSelect, VortexDataTable, useVortexI18n } from '../../components/vortex';
import { BankStatementItem } from '../../types/modular-engine';
import { createStatementColumns } from './bankReconciliationColumns';

interface BankReconciliationStatementsTabProps {
  tokens: any;
  statementItems: BankStatementItem[];
  filteredStatements: BankStatementItem[];
  searchStatement: string;
  setSearchStatement: (val: string) => void;
  statementStatusFilter: string;
  setStatementStatusFilter: (val: string) => void;
  onManualMatch: (item: BankStatementItem) => void;
  hasRecords: boolean;
}

export const BankReconciliationStatementsTab: React.FC<BankReconciliationStatementsTabProps> = ({
  tokens,
  statementItems,
  filteredStatements,
  searchStatement,
  setSearchStatement,
  statementStatusFilter,
  setStatementStatusFilter,
  onManualMatch,
  hasRecords,
}) => {
  const { t } = useVortexI18n();
  const columns = createStatementColumns(tokens, onManualMatch, hasRecords);

  return (
    <div className="space-y-4">
      <div
        className="flex flex-col md:flex-row gap-3 items-center justify-between p-3.5 rounded-[6px] border"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div className="flex items-center gap-3 w-full md:w-auto">
          <div className="w-full md:w-80">
            <VortexInput
              tokens={tokens}
              size="sm"
              leadingIcon={Search}
              value={searchStatement}
              onChange={(val) => setSearchStatement(val)}
              placeholder={t('Buscar referencia, concepto o rastreo SPEI...')}
            />
          </div>

          <div className="w-auto">
            <VortexSelect
              tokens={tokens}
              size="sm"
              value={statementStatusFilter}
              onChange={(val) => setStatementStatusFilter(val)}
              className="w-auto"
            >
              <option value="TODOS">{t('Todos los Estados')}</option>
              <option value="PENDIENTE">{t('PENDIENTE')}</option>
              <option value="CONCILIADO_AUTOMATICO">CONCILIADO AUTOMÁTICO</option>
              <option value="CONCILIADO_MANUAL">CONCILIADO MANUAL</option>
              <option value="EN_ACLARACION">EN ACLARACIÓN</option>
            </VortexSelect>
          </div>
        </div>

        <div className="text-xs" style={{ color: tokens.textSecondary }}>
          
          {t('Mostrando')} {filteredStatements.length} de {statementItems.length} movimientos
        </div>
      </div>

      <VortexDataTable<BankStatementItem>
        tokens={tokens}
        data={filteredStatements}
        rowKey="id"
        emptyMessage="No se encontraron movimientos bancarios que coincidan con los filtros seleccionados."
        columns={columns}
      />
    </div>
  );
};
