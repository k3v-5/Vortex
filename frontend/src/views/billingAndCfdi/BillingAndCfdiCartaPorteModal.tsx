import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type { CreateCartaPorteRequest } from '../../types/modular-engine';

interface BillingAndCfdiCartaPorteModalProps {
  isOpen: boolean;
  onClose: () => void;
  newCartaPorte: CreateCartaPorteRequest;
  setNewCartaPorte: React.Dispatch<React.SetStateAction<CreateCartaPorteRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const BillingAndCfdiCartaPorteModal: React.FC<BillingAndCfdiCartaPorteModalProps> = ({
  isOpen,
  onClose,
  newCartaPorte,
  setNewCartaPorte,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Complemento Carta Porte 3.1"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="ID CFDI Vinculado"
            type="number"
            required
            value={newCartaPorte.cfdiBillingDocumentId}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, cfdiBillingDocumentId: Number(val) })
            }
          />
          <VortexInput
            label={t('Distancia Total (km)')}
            type="number"
            required
            value={newCartaPorte.totalDistRecKm}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, totalDistRecKm: Number(val) })
            }
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Origen (Nombre y RFC)"
            required
            value={newCartaPorte.origenNombre}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, origenNombre: val })
            }
          />
          <VortexInput
            label="Destino (Nombre y RFC)"
            required
            value={newCartaPorte.destinoNombre}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, destinoNombre: val })
            }
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Placa Tracto"
            required
            value={newCartaPorte.placaTracto}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, placaTracto: val })
            }
          />
          <VortexInput
            label={t('Configuración Vehicular')}
            required
            value={newCartaPorte.configVehicular}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, configVehicular: val })
            }
          />
          <VortexInput
            label="Peso Bruto Total (kg)"
            type="number"
            required
            value={newCartaPorte.pesoBrutoTotalKg}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, pesoBrutoTotalKg: Number(val) })
            }
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Operador (Nombre)"
            required
            value={newCartaPorte.operadorNombre}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, operadorNombre: val })
            }
          />
          <VortexInput
            label="Licencia Federal SCT"
            required
            value={newCartaPorte.operadorNumLicencia}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, operadorNumLicencia: val })
            }
          />
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="¿Transporta Materiales Peligrosos (HazMat / NOM-002-SCT)?"
            checked={newCartaPorte.contieneMaterialPeligroso}
            onChange={(checked) =>
              setNewCartaPorte({ ...newCartaPorte, contieneMaterialPeligroso: checked })
            }
          />
        </div>

        {newCartaPorte.contieneMaterialPeligroso && (
          <VortexInput
            label="Póliza de Responsabilidad Ambiental (Mandatoria HazMat) *"
            required
            placeholder="Póliza ecológica vigente"
            value={newCartaPorte.polizaMedAmbiente || ''}
            onChange={(val) =>
              setNewCartaPorte({ ...newCartaPorte, polizaMedAmbiente: val })
            }
          />
        )}

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            size="sm"
          >
            Registrar Carta Porte 3.1
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
