import React from 'react';
import {
  CreditCard,
  Receipt,
  FileCheck,
  ShieldCheck,
  Search,
  RefreshCw,
  Plus,
  FileText,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  CustomerBankDepositDto,
  CustomerPaymentApplicationDto,
  CfdiPaymentComplementRepDto,
} from '../../types/modular-engine';
import { CustomerPaymentRepState, CustomerPaymentRepOperations } from './customerPaymentRepTypes';
import { getCustomerBankDepositColumns } from './customerBankDepositColumns';
import { getCustomerPaymentAppColumns } from './customerPaymentAppColumns';
import { getCfdiPaymentComplementColumns } from './cfdiPaymentComplementColumns';

interface CustomerPaymentRepTabsProps {
  state: CustomerPaymentRepState;
  operations: CustomerPaymentRepOperations;
}

export const CustomerPaymentRepTabs: React.FC<CustomerPaymentRepTabsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    deposits,
    applications,
    complements,
    depositDocs,
    selectedDepositId,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    loading,
    loadData,
    handleSelectDeposit,
  } = state;

  const {
    setShowNewDepositModal,
    handleOpenReconcile,
    handleOpenNewApplication,
    handleOpenStamp,
    handleCancelApplication,
    handleOpenCancelComp,
  } = operations;

  const depositColumns = getCustomerBankDepositColumns(handleOpenReconcile, handleOpenNewApplication);
  const applicationColumns = getCustomerPaymentAppColumns(handleOpenStamp, handleCancelApplication);
  const complementColumns = getCfdiPaymentComplementColumns(handleOpenCancelComp);

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={(tab) => setActiveTab(tab as any)}
        tabs={[
          { id: 'depositos', label: `Depósitos Bancarios (${deposits.length})`, icon: CreditCard },
          { id: 'aplicaciones', label: `Aplicaciones de Pago (${applications.length})`, icon: Receipt },
          { id: 'complements', label: `Complementos REP 2.0 (${complements.length})`, icon: FileCheck },
          { id: 'expedientes', label: 'Expediente Documental', icon: ShieldCheck },
        ]}
      />

      <div className="flex flex-col sm:flex-row justify-between items-center gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <div className="flex items-center gap-2 w-full sm:w-auto">
          <div className="w-full sm:w-72">
            <VortexInput
              leadingIcon={Search}
              placeholder={t('Buscar por folio, cliente, referencia o SPEI...')}
              value={searchTerm}
              onChange={(val) => setSearchTerm(val)}
            />
          </div>

          <div className="w-full sm:w-48">
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: '', label: 'Todos los estatus' },
                { value: 'Pendiente', label: 'Pendiente' },
                { value: 'AplicadoParcial', label: 'Aplicado Parcial' },
                { value: 'AplicadoTotal', label: 'Aplicado Total' },
                { value: 'Timbrado', label: 'Timbrado SAT' },
                { value: 'Cancelado', label: 'Cancelado' },
              ]}
            />
          </div>
        </div>

        <div className="flex items-center gap-2 w-full sm:w-auto justify-end">
          <VortexButton
            variant="ghost"
            onClick={loadData}
            loading={loading}
            icon={RefreshCw}
          />

          {activeTab === 'depositos' && (
            <VortexButton
              variant="primary"
              onClick={() => setShowNewDepositModal(true)}
              icon={Plus}
            >
              Nuevo Depósito Bancario
            </VortexButton>
          )}
        </div>
      </div>

      {activeTab === 'depositos' && (
        <VortexDataTable<CustomerBankDepositDto>
          columns={depositColumns}
          data={deposits}
          onRowClick={(dep) => handleSelectDeposit(dep.id)}
          emptyMessage="No se encontraron depósitos bancarios registrados."
        />
      )}

      {activeTab === 'aplicaciones' && (
        <VortexDataTable<CustomerPaymentApplicationDto>
          columns={applicationColumns}
          data={applications}
          emptyMessage="No hay aplicaciones de pago registradas."
        />
      )}

      {activeTab === 'complements' && (
        <VortexDataTable<CfdiPaymentComplementRepDto>
          columns={complementColumns}
          data={complements}
          emptyMessage="No hay complementos de pago REP 2.0 emitidos."
        />
      )}

      {activeTab === 'expedientes' && (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          <div className="md:col-span-2 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
            <div className="flex justify-between items-center border-b border-[var(--vtx-borderDefault)] pb-3">
              <div>
                <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Documentos Adjuntos al Depósito</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Expediente digital, comprobantes bancarios SPEI, CEP y aviso de remesa</p>
              </div>
              <span className="text-xs font-semibold bg-[var(--vtx-bgElevated)] px-2 py-1 rounded">
                Depósito Activo #{selectedDepositId || 'Ninguno'}
              </span>
            </div>

            {depositDocs.length === 0 ? (
              <div className="text-center py-12 text-[var(--vtx-textMuted)]">
                <FileText className="w-12 h-12 mx-auto text-[var(--vtx-textSecondary)] mb-2" />
                <p>No hay documentos digitalizados anexos a este depósito.</p>
              </div>
            ) : (
              <div className="space-y-2">
                {depositDocs.map((doc) => (
                  <div key={doc.id} className="p-3 border border-[var(--vtx-borderDefault)] rounded-lg flex items-center justify-between hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                    <div className="flex items-center gap-3">
                      <div className="bg-[var(--vtx-semanticCryoBg)] p-2 rounded text-[var(--vtx-semanticCryoText)]">
                        <FileText className="w-5 h-5" />
                      </div>
                      <div>
                        <p className="text-sm font-semibold text-[var(--vtx-textPrimary)]">{doc.nombreArchivo}</p>
                        <p className="text-xs text-[var(--vtx-textMuted)]">
                          {doc.tipoDocumento} • {(doc.tamanoBytes / 1024).toFixed(1)} KB • {new Date(doc.createdAtUtc).toLocaleDateString('es-MX')}
                        </p>
                        <p className="text-xs font-mono text-[var(--vtx-textMuted)]">Control: {doc.hashSha256}</p>
                      </div>
                    </div>
                    <span className="text-xs bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] px-2 py-0.5 rounded font-semibold">
                      Certificado
                    </span>
                  </div>
                ))}
              </div>
            )}
          </div>

          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Bóveda Criptográfica</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Garantía de integridad y trazabilidad conforme a NOM-151 y Seguridad Security Standards.
            </p>
            <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] space-y-2 text-xs">
              <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                <span>Algoritmo Criptográfico:</span>
                <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">Autorización</span>
              </div>
              <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                <span>Aislamiento de Empresa:</span>
                <span className="font-semibold text-[var(--vtx-semanticOkText)]">Multitenant Estricto Certificado</span>
              </div>
              <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                <span>Tolerancia de Centavos:</span>
                <span className="font-semibold">Política Fiscal SAT / Seguridad</span>
              </div>
              <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                <span>Plazo Timbrado REP:</span>
                <span className="font-semibold">Conforme a Calendario SAT Vigente</span>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
