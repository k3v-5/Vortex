import React from 'react';
import { Lock } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateFixedAssetDisposalInvoiceRequest,
  RegisterFixedAssetAcquisitionInvoiceRequest,
  FixedAssetInvoiceConceptDto,
} from '../../types/modular-engine';

interface FixedAssetDisposalAndAcquisitionModalsProps {
  showCreateDisposalModal: boolean;
  setShowCreateDisposalModal: (open: boolean) => void;
  handleCreateDisposal: (e: React.FormEvent) => Promise<void>;
  disposalForm: CreateFixedAssetDisposalInvoiceRequest;
  setDisposalForm: React.Dispatch<
    React.SetStateAction<CreateFixedAssetDisposalInvoiceRequest>
  >;
  invoiceConcepts: FixedAssetInvoiceConceptDto[];
  showCancelDisposalModal: boolean;
  setShowCancelDisposalModal: (open: boolean) => void;
  handleCancelDisposal: (e: React.FormEvent) => Promise<void>;
  cancelDisposalReason: string;
  setCancelDisposalReason: (val: string) => void;
  cancelDisposalToken: string;
  setCancelDisposalToken: (val: string) => void;
  showAcquisitionModal: boolean;
  setShowAcquisitionModal: (open: boolean) => void;
  handleRegisterAcquisition: (e: React.FormEvent) => Promise<void>;
  acquisitionForm: RegisterFixedAssetAcquisitionInvoiceRequest;
  setAcquisitionForm: React.Dispatch<
    React.SetStateAction<RegisterFixedAssetAcquisitionInvoiceRequest>
  >;
}

export const FixedAssetDisposalAndAcquisitionModals: React.FC<
  FixedAssetDisposalAndAcquisitionModalsProps
> = ({
  showCreateDisposalModal,
  setShowCreateDisposalModal,
  handleCreateDisposal,
  disposalForm,
  setDisposalForm,
  invoiceConcepts,
  showCancelDisposalModal,
  setShowCancelDisposalModal,
  handleCancelDisposal,
  cancelDisposalReason,
  setCancelDisposalReason,
  cancelDisposalToken,
  setCancelDisposalToken,
  showAcquisitionModal,
  setShowAcquisitionModal,
  handleRegisterAcquisition,
  acquisitionForm,
  setAcquisitionForm,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateDisposalModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateDisposalModal(false)}
          title={<>Emitir Factura de Enajenación de Activo</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateDisposal} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Activo Fijo a Enajenar"
                value={disposalForm.assetId}
                onChange={(val) =>
                  setDisposalForm({ ...disposalForm, assetId: Number(val) })
                }
                options={[
                  { value: 101, label: 'TR-1024 - Kenworth T680 2024' },
                  { value: 102, label: 'TR-1088 - Freightliner Cascadia 2023' },
                  { value: 103, label: 'TR-0915 - International ProStar 2021' },
                  { value: 201, label: 'REM-5012 - Utility Box 53ft 2022' },
                ]}
              />

              <VortexSelect
                label="Concepto de Activo"
                value={disposalForm.conceptId}
                onChange={(val) =>
                  setDisposalForm({ ...disposalForm, conceptId: Number(val) })
                }
                options={invoiceConcepts.map((c) => ({
                  value: c.id,
                  label: `${c.code} - ${c.name}`,
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="RFC Comprador"
                type="text"
                required
                value={disposalForm.buyerRfc}
                onChange={(val) =>
                  setDisposalForm({
                    ...disposalForm,
                    buyerRfc: val.toUpperCase(),
                  })
                }
              />

              <VortexInput
                label="Régimen Fiscal / CP"
                type="text"
                value={disposalForm.buyerPostalCode}
                onChange={(val) =>
                  setDisposalForm({ ...disposalForm, buyerPostalCode: val })
                }
              />
            </div>

            <VortexInput
              label="Razón Social del Comprador"
              type="text"
              required
              value={disposalForm.buyerName}
              onChange={(val) =>
                setDisposalForm({ ...disposalForm, buyerName: val })
              }
            />

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Precio Venta"
                type="number"
                step="0.01"
                required
                value={disposalForm.salePrice}
                onChange={(val) =>
                  setDisposalForm({ ...disposalForm, salePrice: Number(val) })
                }
              />

              <VortexSelect
                label={t('Moneda')}
                value={disposalForm.currency}
                onChange={(val) =>
                  setDisposalForm({ ...disposalForm, currency: val })
                }
                options={[
                  { value: 'MXN', label: 'MXN' },
                  { value: 'USD', label: 'USD' },
                ]}
              />

              <VortexInput
                label={t('Tipo de Cambio')}
                type="number"
                step="0.0001"
                value={disposalForm.exchangeRate}
                onChange={(val) =>
                  setDisposalForm({
                    ...disposalForm,
                    exchangeRate: Number(val),
                  })
                }
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-xl space-y-2">
              <div className="flex items-center justify-between text-xs text-[var(--vtx-semanticWarnText)] font-semibold">
                <span className="flex items-center gap-1.5">
                  <Lock className="w-3.5 h-3.5" />
                  Token de Autorización (Políticas Especializadas)
                </span>
              </div>
              <VortexInput
                type="text"
                placeholder="Token de autorización (opcional o mandatorio según política)..."
                value={disposalForm.approvalToken || ''}
                onChange={(val) =>
                  setDisposalForm({ ...disposalForm, approvalToken: val })
                }
                className="font-mono text-[var(--vtx-semanticWarnText)]"
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateDisposalModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Factura Borrador
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCancelDisposalModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCancelDisposalModal(false)}
          title={<>Cancelar Factura de Activo</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCancelDisposal} className="space-y-4 text-sm">
            <VortexTextarea
              label={t('Motivo de Cancelación SAT')}
              required
              rows={3}
              value={cancelDisposalReason}
              onChange={(val) => setCancelDisposalReason(val)}
              placeholder={t('01 - Comprobante emitido con errores con relación...')}
            />

            <div>
              <div className="flex items-center justify-between text-xs text-[var(--vtx-semanticWarnText)] font-semibold mb-1">
                <span>Token de Autorización</span>
              </div>
              <VortexInput
                type="text"
                placeholder="Token de autorización..."
                value={cancelDisposalToken}
                onChange={(val) => setCancelDisposalToken(val)}
                className="font-mono text-[var(--vtx-semanticWarnText)]"
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCancelDisposalModal(false)}
              >
                
                {t('Volver')}
              </VortexButton>
              <VortexButton variant="danger" type="submit">
                
                {t('Confirmar Cancelación')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAcquisitionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAcquisitionModal(false)}
          title={<>Registrar Factura de Compra de Activo</>}
          maxWidthClass="max-w-md"
        >
          <form
            onSubmit={handleRegisterAcquisition}
            className="space-y-4 text-sm"
          >
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio Factura Proveedor"
                type="text"
                required
                placeholder="KW-2026-99"
                value={acquisitionForm.providerInvoiceFolio}
                onChange={(val) =>
                  setAcquisitionForm({
                    ...acquisitionForm,
                    providerInvoiceFolio: val.toUpperCase(),
                  })
                }
              />

              <VortexInput
                label={t('RFC Proveedor')}
                type="text"
                required
                placeholder="TAM960115XX1"
                value={acquisitionForm.providerRfc}
                onChange={(val) =>
                  setAcquisitionForm({
                    ...acquisitionForm,
                    providerRfc: val.toUpperCase(),
                  })
                }
              />
            </div>

            <VortexInput
              label={t('Razón Social del Proveedor')}
              type="text"
              required
              placeholder="Kenworth / Utility Trailers..."
              value={acquisitionForm.providerName}
              onChange={(val) =>
                setAcquisitionForm({
                  ...acquisitionForm,
                  providerName: val,
                })
              }
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Importe Total')}
                type="number"
                step="0.01"
                required
                value={acquisitionForm.totalAmount}
                onChange={(val) =>
                  setAcquisitionForm({
                    ...acquisitionForm,
                    totalAmount: Number(val),
                  })
                }
              />

              <VortexSelect
                label={t('Moneda')}
                value={acquisitionForm.currency}
                onChange={(val) =>
                  setAcquisitionForm({ ...acquisitionForm, currency: val })
                }
                options={[
                  { value: 'MXN', label: 'MXN' },
                  { value: 'USD', label: 'USD' },
                ]}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowAcquisitionModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Compra
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
