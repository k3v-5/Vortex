import React, { useMemo } from 'react';
import {
  FileText,
  FileCheck2,
  FileSpreadsheet,
  Users,
  Plus,
  Search,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexSelect,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import { VendorContraReceiptState } from './useVendorContraReceiptState';
import { VendorContraReceiptOperations } from './useVendorContraReceiptOperations';
import { getContraReceiptsColumns } from './vendorContraReceiptColumns';
import {
  getTaxInvoicesColumns,
  getDiotColumns,
  getBeneficiariesColumns,
} from './vendorContraReceiptSecondaryColumns';

interface VendorContraReceiptTabsProps {
  state: VendorContraReceiptState;
  operations: VendorContraReceiptOperations;
}

export const VendorContraReceiptTabs: React.FC<VendorContraReceiptTabsProps> = ({ state, operations }) => {
  const { t: vt } = useVortexI18n();
  const tabItems = useMemo(
    () => [
      { id: 'contrarecibos', label: 'Contra-Recibos Emitidos', icon: FileText, badge: state.contraReceipts.length },
      { id: 'boveda', label: 'Bóveda Fiscal CFDI 4.0', icon: FileCheck2, badge: state.taxInvoices.length },
      { id: 'diot', label: 'Generador DIOT SAT (Anexo 8)', icon: FileSpreadsheet, badge: state.diotRecords.length },
      { id: 'beneficiarios', label: 'Beneficiarios de Pago CxP', icon: Users, badge: state.beneficiaries.length },
    ],
    [state.contraReceipts.length, state.taxInvoices.length, state.diotRecords.length, state.beneficiaries.length]
  );

  const contraReceiptsColumns = useMemo(
    () =>
      getContraReceiptsColumns(
        (cr) => {
          state.setSelectedContraReceipt(cr);
          state.setShowDetailModal(true);
        },
        operations.handleApproveContraReceipt,
        operations.handleCancelContraReceipt
      ),
    [operations]
  );

  const taxInvoicesColumns = useMemo(
    () => getTaxInvoicesColumns(operations.handleValidateTaxInvoice),
    [operations]
  );

  const diotColumns = useMemo(() => getDiotColumns(), []);
  const beneficiariesColumns = useMemo(() => getBeneficiariesColumns(), []);

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabItems}
        activeTab={state.activeTab}
        onChange={(t) => state.setActiveTab(t as any)}
      />

      {state.activeTab === 'contrarecibos' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between gap-3">
            <form onSubmit={operations.handleSearch} className="flex gap-2 flex-1 max-w-md">
              <div className="flex-1">
                <VortexInput
                  type="text"
                  placeholder={vt('Buscar folio, proveedor o RFC...')}
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                  leadingIcon={Search}
                />
              </div>
              <VortexButton type="submit" variant="secondary">
                
                {vt('Buscar')}
              </VortexButton>
            </form>

            <div className="flex gap-2 items-center">
              <div className="w-56">
                <VortexSelect
                  value={state.statusFilter}
                  onChange={(val) => state.setStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'Draft', label: 'Borrador' },
                    { value: 'PendingReview', label: 'En Revisión' },
                    { value: 'ApprovedForPayment', label: 'Aprobado para Pago' },
                    { value: 'PartiallyPaid', label: 'Pago Parcial' },
                    { value: 'PaidInFull', label: 'Pagado Total' },
                    { value: 'Cancelled', label: 'Cancelado' },
                  ]}
                />
              </div>

              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setShowNewContraReceiptModal(true)}
              >
                Nuevo Contra-Recibo
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={contraReceiptsColumns}
            data={state.contraReceipts}
            emptyMessage="No se encontraron contra-recibos registrados."
          />
        </div>
      )}

      {state.activeTab === 'boveda' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between gap-3">
            <form onSubmit={operations.handleSearch} className="flex gap-2 flex-1 max-w-md">
              <div className="flex-1">
                <VortexInput
                  type="text"
                  placeholder={vt('Buscar UUID, folio o proveedor...')}
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                  leadingIcon={Search}
                />
              </div>
              <VortexButton type="submit" variant="secondary">
                
                {vt('Buscar')}
              </VortexButton>
            </form>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowNewTaxInvoiceModal(true)}
            >
              Registrar Factura Fiscal
            </VortexButton>
          </div>

          <VortexDataTable
            columns={taxInvoicesColumns}
            data={state.taxInvoices}
            emptyMessage="No hay facturas fiscales registradas en la bóveda."
          />
        </div>
      )}

      {state.activeTab === 'diot' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl">
            <div className="flex items-center gap-4">
              <div className="w-40">
                <label className="block text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] mb-1">{vt('Ejercicio Fiscal')}</label>
                <VortexSelect
                  value={String(state.diotYear)}
                  onChange={(val) => state.setDiotYear(Number(val))}
                  options={[
                    { value: '2026', label: '2026' },
                    { value: '2025', label: '2025' },
                    { value: '2024', label: '2024' },
                  ]}
                />
              </div>

              <div className="w-48">
                <label className="block text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] mb-1">Mes Calendario</label>
                <VortexSelect
                  value={String(state.diotMonth)}
                  onChange={(val) => state.setDiotMonth(Number(val))}
                  options={[
                    'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
                    'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'
                  ].map((m, idx) => ({
                    value: String(idx + 1),
                    label: `${String(idx + 1).padStart(2, '0')} - ${m}`,
                  }))}
                />
              </div>
            </div>

            <div className="flex items-center gap-3">
              <VortexButton
                variant="primary"
                icon={FileSpreadsheet}
                onClick={operations.handleGenerateDiotBatch}
              >
                Generar Archivo Oficial Batch TXT SAT (Anexo 8)
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={diotColumns}
            data={state.diotRecords}
            emptyMessage="No hay operaciones pagadas para el ejercicio y mes seleccionados."
          />
        </div>
      )}

      {state.activeTab === 'beneficiarios' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between gap-3">
            <form onSubmit={operations.handleSearch} className="flex gap-2 flex-1 max-w-md">
              <div className="flex-1">
                <VortexInput
                  type="text"
                  placeholder={vt('Buscar beneficiario, RFC o CLABE...')}
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                  leadingIcon={Search}
                />
              </div>
              <VortexButton type="submit" variant="secondary">
                
                {vt('Buscar')}
              </VortexButton>
            </form>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowNewBeneficiaryModal(true)}
            >
              Nuevo Beneficiario
            </VortexButton>
          </div>

          <VortexDataTable
            columns={beneficiariesColumns}
            data={state.beneficiaries}
            emptyMessage="No hay beneficiarios de pago registrados."
          />
        </div>
      )}
    </div>
  );
};
