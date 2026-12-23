import React from 'react';
import {
  VortexModal,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { FleetMasterState } from './useFleetMasterState';
import { FleetMasterOperations } from './useFleetMasterOperations';
import { CompanyProvisioningWizardModal } from './CompanyProvisioningWizardModal';

export interface FleetMasterCompanyModalsProps {
  state: FleetMasterState;
  operations: FleetMasterOperations;
}

export const FleetMasterCompanyModals: React.FC<FleetMasterCompanyModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Company Detail Modal */}
      {state.showCompanyDetailModal && state.selectedCompanyDetails && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCompanyDetailModal(false)}
          title={`Expediente Corporativo: ${state.selectedCompanyDetails.businessName}`}
          subtitle={`RFC: ${state.selectedCompanyDetails.rfc}`}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4 text-xs">
            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="font-bold uppercase mb-2 text-[var(--vtx-textPrimary)]">
                Domicilio Fiscal SAT
              </h4>
              <p className="text-[var(--vtx-textSecondary)]">
                {state.selectedCompanyDetails.taxProfile?.fiscalStreet} #{state.selectedCompanyDetails.taxProfile?.exteriorNumber},{' '}
                {state.selectedCompanyDetails.taxProfile?.colony}, C.P. {state.selectedCompanyDetails.taxProfile?.postalCode},{' '}
                {state.selectedCompanyDetails.taxProfile?.municipality}, {state.selectedCompanyDetails.taxProfile?.state}
              </p>
              <p className="mt-1 text-[var(--vtx-textMuted)]">
                Permiso General SCT: <span className="font-mono text-[var(--vtx-semanticCryoText)]">{state.selectedCompanyDetails.taxProfile?.sctGeneralPermitNumber || 'N/A'}</span>
              </p>
            </div>

            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="font-bold uppercase mb-2 text-[var(--vtx-textPrimary)]">
                Certificado de Sello Digital (CSD SAT)
              </h4>
              <div className="grid grid-cols-2 gap-2">
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">No. Certificado:</span>
                  <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
                    {state.selectedCompanyDetails.digitalCertificate?.certificateNumber}
                  </span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Vigencia Restante:</span>
                  <span className="font-semibold text-[var(--vtx-semanticOkText)]">
                    {state.selectedCompanyDetails.digitalCertificate?.daysUntilCertificateExpiry} días
                  </span>
                </div>
              </div>
            </div>

            <div className="p-4 rounded-xl border bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
              <h4 className="font-bold uppercase mb-2 text-[var(--vtx-textPrimary)]">
                Series y Folios de Facturación
              </h4>
              <div className="grid grid-cols-2 gap-2">
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Serie CFDI / Siguiente Folio:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    
                    {t('Serie')} {state.selectedCompanyDetails.billingConfig?.invoiceSeries} (Folio #{state.selectedCompanyDetails.billingConfig?.nextInvoiceFolio})
                  </span>
                </div>
                <div>
                  <span className="block text-[11px] text-[var(--vtx-textMuted)]">Serie Carta Porte / Folio:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    
                    {t('Serie')} {state.selectedCompanyDetails.billingConfig?.cartaPorteSeries} (Folio #{state.selectedCompanyDetails.billingConfig?.nextCartaPorteFolio})
                  </span>
                </div>
              </div>
            </div>

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => state.setShowCompanyDetailModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Compliance Modal */}
      {state.showComplianceModal && state.complianceResult && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowComplianceModal(false)}
          title={`Cumplimiento Fiscal SAT: ${state.complianceResult.businessName}`}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-4">
            <div
              className={`p-4 rounded-xl border ${
                state.complianceResult.isCompliant
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <span className="font-bold block mb-1">
                {state.complianceResult.isCompliant ? 'CUMPLIMIENTO FISCAL APROBADO' : 'INCONSISTENCIAS DETECTADAS'}
              </span>
              <p className="text-xs">{state.complianceResult.message}</p>
            </div>

            {state.complianceResult.issues.length > 0 && (
              <div className="space-y-1.5">
                <span className="text-xs font-bold uppercase text-[var(--vtx-textPrimary)]">
                  Inconsistencias:
                </span>
                <ul className="space-y-1">
                  {state.complianceResult.issues.map((issue, idx) => (
                    <li key={idx} className="text-xs flex items-start gap-1.5 text-[var(--vtx-semanticCritText)]">
                      <span>•</span>
                      <span>{issue}</span>
                    </li>
                  ))}
                </ul>
              </div>
            )}

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => state.setShowComplianceModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Create Company 5-Step Provisioning Wizard */}
      {state.showCreateCompanyModal && (
        <CompanyProvisioningWizardModal
          onClose={() => state.setShowCreateCompanyModal(false)}
          onProvisioned={async (res) => {
            state.setSuccessMsg(`Empresa ${res.company.businessName} provisionada correctamente.`);
            await operations.loadData();
          }}
        />
      )}
    </>
  );
};
