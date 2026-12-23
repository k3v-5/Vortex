import React from 'react';
import {
  VortexDataTable,
  type VortexDataTableColumn,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  SubcontractorCarrierDto,
  SubcontractorBankAccountDto,
  SubcontractorTripAgreementDto,
  SubcontractorTripAdvanceDto,
} from '../../types/modular-engine';
import { SubcontractorCarrierTabId } from './types';

interface SubcontractorCarrierTabsContentProps {
  activeTab: SubcontractorCarrierTabId;
  carriers: SubcontractorCarrierDto[];
  carrierColumns: VortexDataTableColumn<SubcontractorCarrierDto>[];
  agreements: SubcontractorTripAgreementDto[];
  agreementColumns: VortexDataTableColumn<SubcontractorTripAgreementDto>[];
  advances: SubcontractorTripAdvanceDto[];
  advanceColumns: VortexDataTableColumn<SubcontractorTripAdvanceDto>[];
  reconciliationColumns: VortexDataTableColumn<SubcontractorTripAgreementDto>[];
  selectedAgreementId: number | null;
  selectedCarrierForBank: number | null;
  carrierBankAccounts: SubcontractorBankAccountDto[];
  onCloseBankPanel: () => void;
  onOpenCarrierModal: () => void;
  onOpenAgreementModal: () => void;
  onOpenAdvanceModal: () => void;
  onOpenVehicleModal: () => void;
}

export const SubcontractorCarrierTabsContent: React.FC<SubcontractorCarrierTabsContentProps> = ({
  activeTab,
  carriers,
  carrierColumns,
  agreements,
  agreementColumns,
  advances,
  advanceColumns,
  reconciliationColumns,
  selectedAgreementId,
  selectedCarrierForBank,
  carrierBankAccounts,
  onCloseBankPanel,
  onOpenCarrierModal,
  onOpenAgreementModal,
  onOpenAdvanceModal,
  onOpenVehicleModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      {activeTab === 'padron' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Catálogo Maestro de Permisionarios</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Expediente fiscal y legal acreditado ante SICT con firma digital Control.
              </p>
            </div>
            <VortexButton variant="primary" onClick={onOpenCarrierModal}>
              + Registrar Permisionario
            </VortexButton>
          </div>

          <VortexDataTable<SubcontractorCarrierDto>
            data={carriers}
            columns={carrierColumns}
            emptyMessage="No hay permisionarios registrados para esta empresa."
          />

          {selectedCarrierForBank && (
            <div className="mt-6 p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl">
              <div className="flex justify-between items-center mb-3">
                <h4 className="font-semibold text-[var(--vtx-textPrimary)] text-sm">
                  Cuentas Bancarias de Dispersión SPEI (Permisionario Id #{selectedCarrierForBank})
                </h4>
                <VortexButton size="xs" variant="ghost" onClick={onCloseBankPanel}>
                  Cerrar Panel
                </VortexButton>
              </div>
              {carrierBankAccounts.length === 0 ? (
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  No hay cuentas bancarias registradas para este permisionario.
                </p>
              ) : (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                  {carrierBankAccounts.map((b) => (
                    <div
                      key={b.id}
                      className="p-3 rounded-xl border bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)] text-xs"
                    >
                      <div className="font-semibold text-[var(--vtx-textPrimary)]">
                        {b.bankName} (Clave {b.bankCode})
                      </div>
                      <div className="font-mono text-[var(--vtx-textSecondary)] mt-1">CLABE: {b.clabe}</div>
                      <div className="text-[var(--vtx-textMuted)] mt-0.5">{t('Beneficiario:')} {b.beneficiaryName}</div>
                      <div className="text-[var(--vtx-semanticOkText)] font-medium mt-1">
                        {b.isDefault ? '★ Cuenta Principal' : 'Secundaria'} • {b.currency}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}
        </div>
      )}

      {activeTab === 'asignacion' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
                Asignación de Unidades & Operadores Permisionarios
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Control de flota subcontratada. Valida vigencia de seguro y licencias federales SCT.
              </p>
            </div>
            <VortexButton variant="primary" onClick={onOpenVehicleModal}>
              + Nueva Asignación Vehicular
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-4">
            <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl text-xs space-y-2">
              <div className="font-semibold text-[var(--vtx-semanticCryoText)] text-sm">Resumen de Asignaciones Rápidas</div>
              <p className="text-[var(--vtx-textSecondary)]">
                Seleccione un permisionario del padrón para asignarle número económico, placas federales y remolques autorizados.
              </p>
            </div>

            <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl text-xs space-y-2">
              <div className="font-semibold text-[var(--vtx-semanticOkText)] text-sm">Validación de Póliza y Licencia</div>
              <p className="text-[var(--vtx-textSecondary)]">
                El sistema valida automáticamente que la póliza de responsabilidad civil esté vigente y el número de licencia federal activo.
              </p>
            </div>
          </div>
        </div>
      )}

      {activeTab === 'convenios' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
                Convenios de Flete Pactados (Retención 4% IVA)
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Fórmula SAT: Subtotal + (Subtotal × 0.16) - (Subtotal × 0.04) = Total Convenio.
              </p>
            </div>
            <VortexButton variant="primary" onClick={onOpenAgreementModal}>
              + Nuevo Convenio de Flete
            </VortexButton>
          </div>

          <VortexDataTable<SubcontractorTripAgreementDto>
            data={agreements}
            columns={agreementColumns}
            emptyMessage="No hay convenios de flete registrados."
          />
        </div>
      )}

      {activeTab === 'anticipos' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
                Depósitos & Anticipos en Ruta a Permisionarios
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Dispersión bancaria controlada vía SPEI vinculada a folio de viaje.
              </p>
            </div>
            <VortexButton variant="primary" onClick={onOpenAdvanceModal}>
              + Solicitar Anticipo en Ruta
            </VortexButton>
          </div>

          <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl text-xs flex items-center justify-between text-[var(--vtx-textSecondary)]">
            <span>
              Convenio seleccionado:{' '}
              <strong className="text-[var(--vtx-textPrimary)]">
                {selectedAgreementId ? `#${selectedAgreementId}` : 'Ninguno seleccionado'}
              </strong>
            </span>
          </div>

          <VortexDataTable<SubcontractorTripAdvanceDto>
            data={advances}
            columns={advanceColumns}
            emptyMessage="No hay anticipos registrados para el convenio seleccionado."
          />
        </div>
      )}

      {activeTab === 'conciliacion' && (
        <div className="space-y-4">
          <div>
            <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
              Conciliación de Facturas de Flete Permisionario (CFDI 4.0)
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Cruce automático contra UUID SAT de 36 caracteres y verificación de coincidencia exacta de importe convenido.
            </p>
          </div>

          <VortexDataTable<SubcontractorTripAgreementDto>
            data={agreements}
            columns={reconciliationColumns}
            emptyMessage="No hay convenios para conciliar."
          />
        </div>
      )}
    </div>
  );
};
