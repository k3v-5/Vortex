import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateFixedAssetTypeRequest,
  CreateFixedAssetInvoiceConceptRequest,
} from '../../types/modular-engine';

interface FixedAssetCatalogModalsProps {
  showCreateTypeModal: boolean;
  setShowCreateTypeModal: (open: boolean) => void;
  handleCreateType: (e: React.FormEvent) => Promise<void>;
  typeForm: CreateFixedAssetTypeRequest;
  setTypeForm: React.Dispatch<
    React.SetStateAction<CreateFixedAssetTypeRequest>
  >;
  showCreateConceptModal: boolean;
  setShowCreateConceptModal: (open: boolean) => void;
  handleCreateConcept: (e: React.FormEvent) => Promise<void>;
  conceptForm: CreateFixedAssetInvoiceConceptRequest;
  setConceptForm: React.Dispatch<
    React.SetStateAction<CreateFixedAssetInvoiceConceptRequest>
  >;
}

export const FixedAssetCatalogModals: React.FC<
  FixedAssetCatalogModalsProps
> = ({
  showCreateTypeModal,
  setShowCreateTypeModal,
  handleCreateType,
  typeForm,
  setTypeForm,
  showCreateConceptModal,
  setShowCreateConceptModal,
  handleCreateConcept,
  conceptForm,
  setConceptForm,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateTypeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTypeModal(false)}
          title={<>Nuevo Tipo de Activo</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateType} className="space-y-4 text-sm">
            <VortexInput
              label="Código de Tipo"
              type="text"
              required
              placeholder="ej. DOLLY_TRIDEM"
              value={typeForm.assetTypeCode}
              onChange={(val) =>
                setTypeForm({
                  ...typeForm,
                  assetTypeCode: val.toUpperCase(),
                })
              }
            />

            <VortexInput
              label={t('Nombre Descriptivo')}
              type="text"
              required
              placeholder={t('Dolly Convertidor Tridem...')}
              value={typeForm.name}
              onChange={(val) => setTypeForm({ ...typeForm, name: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="% Depreciación Anual"
                type="number"
                step="0.01"
                required
                value={typeForm.annualDepreciationPercentage}
                onChange={(val) =>
                  setTypeForm({
                    ...typeForm,
                    annualDepreciationPercentage: Number(val),
                  })
                }
              />

              <VortexInput
                label="Vida Útil (Meses)"
                type="number"
                required
                value={typeForm.usefulLifeMonths}
                onChange={(val) =>
                  setTypeForm({
                    ...typeForm,
                    usefulLifeMonths: Number(val),
                  })
                }
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateTypeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Tipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateConceptModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateConceptModal(false)}
          title={<>Nuevo Concepto de Activo</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateConcept} className="space-y-4 text-sm">
            <VortexInput
              label="Clave Concepto"
              type="text"
              required
              placeholder="ej. VENTA_MONTACARGAS"
              value={conceptForm.code}
              onChange={(val) =>
                setConceptForm({ ...conceptForm, code: val.toUpperCase() })
              }
            />

            <VortexInput
              label={t('Descripción')}
              type="text"
              required
              placeholder="Venta de equipo de patio..."
              value={conceptForm.name}
              onChange={(val) =>
                setConceptForm({ ...conceptForm, name: val })
              }
            />

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateConceptModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Concepto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
