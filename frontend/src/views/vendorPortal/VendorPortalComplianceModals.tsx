import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { VendorPortalState } from './useVendorPortalState';
import { VendorPortalOperations } from './useVendorPortalOperations';

interface VendorPortalComplianceModalsProps {
  state: VendorPortalState;
  operations: VendorPortalOperations;
}

export const VendorPortalComplianceModals: React.FC<VendorPortalComplianceModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showUploadDocModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowUploadDocModal(false)}
          title="Subir Documento de Cumplimiento"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleUploadDocument} className="space-y-3">
            <VortexSelect
              label={t('Tipo de Documento')}
              value={state.docPayload.documentType}
              onChange={(val) =>
                state.setDocPayload({ ...state.docPayload, documentType: val })
              }
              options={[
                { value: 'OPINION_32D', label: 'Opinión de Cumplimiento SAT (32-D)' },
                { value: 'CSF_SAT', label: 'Constancia de Situación Fiscal (CSF)' },
                { value: 'CERTIFICADO_CTPAT', label: 'Certificado Seguridad Operativa / BASC' },
                { value: 'POLIZA_SEGURO', label: 'Póliza de Seguro de Carga' },
              ]}
            />

            <VortexInput
              label="Folio del Documento"
              type="text"
              value={state.docPayload.documentFolio}
              onChange={(val) =>
                state.setDocPayload({ ...state.docPayload, documentFolio: val })
              }
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Fecha Emisión')}
                type="date"
                value={state.docPayload.issueDate}
                onChange={(val) =>
                  state.setDocPayload({ ...state.docPayload, issueDate: val })
                }
                required
              />
              <VortexInput
                label="Fecha Vencimiento"
                type="date"
                value={state.docPayload.expiryDate || ''}
                onChange={(val) =>
                  state.setDocPayload({ ...state.docPayload, expiryDate: val })
                }
              />
            </div>

            <VortexInput
              label="Nombre del Archivo"
              type="text"
              value={state.docPayload.fileName}
              onChange={(val) =>
                state.setDocPayload({ ...state.docPayload, fileName: val })
              }
              required
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowUploadDocModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Cargar Expediente
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showAccountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAccountModal(false)}
          title="Registrar Cuenta de Portal de Proveedores"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleCreateAccount} className="space-y-3">
            <VortexInput
              label="Usuario de Acceso"
              type="text"
              value={state.accountPayload.userName}
              onChange={(val) =>
                state.setAccountPayload({
                  ...state.accountPayload,
                  userName: val,
                })
              }
              required
            />

            <VortexInput
              label="Contraseña Inicial"
              type="password"
              value={state.accountPayload.password}
              onChange={(val) =>
                state.setAccountPayload({
                  ...state.accountPayload,
                  password: val,
                })
              }
              required
            />

            <VortexInput
              label="Nombre de Contacto"
              type="text"
              value={state.accountPayload.contactName}
              onChange={(val) =>
                state.setAccountPayload({
                  ...state.accountPayload,
                  contactName: val,
                })
              }
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Correo Electrónico')}
                type="email"
                value={state.accountPayload.contactEmail}
                onChange={(val) =>
                  state.setAccountPayload({
                    ...state.accountPayload,
                    contactEmail: val,
                  })
                }
                required
              />
              <VortexInput
                label={t('Teléfono')}
                type="text"
                value={state.accountPayload.contactPhone}
                onChange={(val) =>
                  state.setAccountPayload({
                    ...state.accountPayload,
                    contactPhone: val,
                  })
                }
                required
              />
            </div>

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowAccountModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Crear Cuenta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
