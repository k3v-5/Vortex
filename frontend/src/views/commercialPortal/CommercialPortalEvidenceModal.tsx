import React from 'react';
import { UploadDeliveryEvidenceRequest } from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalEvidenceModalProps {
  showEvidenceModal: boolean;
  onCloseEvidenceModal: () => void;
  evidenceForm: UploadDeliveryEvidenceRequest;
  setEvidenceForm: (form: UploadDeliveryEvidenceRequest) => void;
  onUploadEvidence: (e?: React.FormEvent) => void;
}

export const CommercialPortalEvidenceModal: React.FC<CommercialPortalEvidenceModalProps> = ({
  showEvidenceModal,
  onCloseEvidenceModal,
  evidenceForm,
  setEvidenceForm,
  onUploadEvidence,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  if (!showEvidenceModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onCloseEvidenceModal}
      title={t('Carga de Evidencia Digital de Entrega (e-POD)')}
    >
      <div className="space-y-4 text-xs">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Folio de Orden de Embarque *
            </label>
            <VortexInput
              size="sm"
              placeholder="ORD-2026-9000"
              value={evidenceForm.shippingOrderFolio}
              onChange={val => setEvidenceForm({ ...evidenceForm, shippingOrderFolio: val.toUpperCase() })}
            />
          </div>

          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Tipo de Evidencia *
            </label>
            <VortexSelect
              size="sm"
              value={evidenceForm.evidenceType.toString()}
              onChange={val => setEvidenceForm({ ...evidenceForm, evidenceType: val as any })}
              options={[
                { value: 'SignedPod', label: 'Remisión / Acuse Firmado' },
                { value: 'ScaleTicket', label: 'Ticket de Báscula / Pesaje' },
                { value: 'DeliveryPhoto', label: 'Fotografía de Entrega en Andén' },
                { value: 'CustomsClearance', label: 'Pedimento / Despacho Aduanal' },
                { value: 'VendorInvoiceXml', label: 'XML Factura de Proveedor' },
              ]}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Nombre de Quien Recibe *
            </label>
            <VortexInput
              size="sm"
              placeholder="Lic. Pedro Sanchez Bodeguero"
              value={evidenceForm.receiverPersonName}
              onChange={val => setEvidenceForm({ ...evidenceForm, receiverPersonName: val })}
            />
          </div>

          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Nombre del Archivo *
            </label>
            <VortexInput
              size="sm"
              placeholder="Remision_Firmada_9000.pdf"
              value={evidenceForm.fileName}
              onChange={val => setEvidenceForm({ ...evidenceForm, fileName: val })}
            />
          </div>
        </div>

        <div>
          <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
            Dirección o Andén de Entrega
          </label>
          <VortexInput
            size="sm"
            placeholder={t('Andén 12, Cedis Apodaca, NL')}
            value={evidenceForm.deliveryLocationAddress || ''}
            onChange={val => setEvidenceForm({ ...evidenceForm, deliveryLocationAddress: val })}
          />
        </div>

        <div>
          <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
            Observaciones de Entrega
          </label>
          <VortexTextarea
            rows={2}
            placeholder="Sello completo, firma y hora de recibido 14:30 hrs"
            value={evidenceForm.notes || ''}
            onChange={val => setEvidenceForm({ ...evidenceForm, notes: val })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
          <VortexButton variant="secondary" onClick={onCloseEvidenceModal}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onUploadEvidence}>
            Guardar Evidencia Digital
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
