import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { XmlCfdiAuditRecordDto } from '../../types/modular-engine';

interface FiscalConfrontaXmlModalsProps {
  isXmlModalOpen: boolean;
  setIsXmlModalOpen: (open: boolean) => void;
  xmlUuid: string;
  setXmlUuid: (val: string) => void;
  xmlSeries: string;
  setXmlSeries: (val: string) => void;
  xmlFolio: string;
  setXmlFolio: (val: string) => void;
  xmlType: string;
  setXmlType: (val: string) => void;
  xmlIssuerRfc: string;
  setXmlIssuerRfc: (val: string) => void;
  xmlIssuerName: string;
  setXmlIssuerName: (val: string) => void;
  xmlReceiverRfc: string;
  setXmlReceiverRfc: (val: string) => void;
  xmlReceiverName: string;
  setXmlReceiverName: (val: string) => void;
  xmlPacRfc: string;
  setXmlPacRfc: (val: string) => void;
  xmlSubtotal: number;
  setXmlSubtotal: (val: number) => void;
  xmlTaxes: number;
  setXmlTaxes: (val: number) => void;
  xmlTotal: number;
  setXmlTotal: (val: number) => void;
  xmlSnippet: string;
  setXmlSnippet: (val: string) => void;
  handleIngestXml: () => void;

  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  selectedXml: XmlCfdiAuditRecordDto | null;
  cancelDate: string;
  setCancelDate: (val: string) => void;
  cancelReason: string;
  setCancelReason: (val: string) => void;
  handleReconcileCancellation: () => void;
}

export const FiscalConfrontaXmlModals: React.FC<FiscalConfrontaXmlModalsProps> = (props) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={props.isXmlModalOpen}
        onClose={() => props.setIsXmlModalOpen(false)}
        title={t('Ingestar Comprobante CFDI 4.0 para Auditoría')}
      >
        <div className="space-y-4 text-xs">
          <VortexInput
            label="Folio Fiscal (UUID)"
            type="text"
            value={props.xmlUuid}
            onChange={val => props.setXmlUuid(val.toUpperCase())}
            className="font-mono"
          />
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label={t('Serie')}
              type="text"
              value={props.xmlSeries}
              onChange={val => props.setXmlSeries(val)}
              className="font-mono"
            />
            <VortexInput
              label={t('Folio')}
              type="text"
              value={props.xmlFolio}
              onChange={val => props.setXmlFolio(val)}
              className="font-mono"
            />
            <VortexSelect
              label="Tipo CFDI"
              value={props.xmlType}
              onChange={val => props.setXmlType(val)}
              options={[
                { value: 'INGRESO', label: 'Ingreso (I)' },
                { value: 'EGRESO', label: 'Egreso (E)' },
                { value: 'TRASLADO', label: 'Traslado (T)' },
                { value: 'NOMINA', label: 'Nómina (N)' },
                { value: 'PAGO', label: 'Pago (P)' },
              ]}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('RFC Emisor')}
              type="text"
              value={props.xmlIssuerRfc}
              onChange={val => props.setXmlIssuerRfc(val.toUpperCase())}
              className="font-mono"
            />
            <VortexInput
              label="Nombre Emisor"
              type="text"
              value={props.xmlIssuerName}
              onChange={val => props.setXmlIssuerName(val)}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('RFC Receptor')}
              type="text"
              value={props.xmlReceiverRfc}
              onChange={val => props.setXmlReceiverRfc(val.toUpperCase())}
              className="font-mono"
            />
            <VortexInput
              label="Nombre Receptor"
              type="text"
              value={props.xmlReceiverName}
              onChange={val => props.setXmlReceiverName(val)}
            />
          </div>
          <VortexInput
            label="RFC Proveedor Autorizado de Certificación (PAC)"
            type="text"
            value={props.xmlPacRfc}
            onChange={val => props.setXmlPacRfc(val.toUpperCase())}
            className="font-mono"
          />
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label={t('Subtotal')}
              type="number"
              value={props.xmlSubtotal}
              onChange={val => props.setXmlSubtotal(Number(val))}
              className="font-mono"
            />
            <VortexInput
              label="Impuestos"
              type="number"
              value={props.xmlTaxes}
              onChange={val => props.setXmlTaxes(Number(val))}
              className="font-mono"
            />
            <VortexInput
              label={t('Total')}
              type="number"
              value={props.xmlTotal}
              onChange={val => props.setXmlTotal(Number(val))}
              className="font-mono"
            />
          </div>
          <VortexTextarea
            label="Snippet XML"
            rows={2}
            value={props.xmlSnippet}
            onChange={val => props.setXmlSnippet(val)}
            className="font-mono text-[10px]"
          />
          <div className="flex justify-end gap-2 pt-2 border-t">
            <VortexButton variant="secondary" onClick={() => props.setIsXmlModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleIngestXml}>
              Ingestar y Auditar
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={props.isCancelModalOpen}
        onClose={() => props.setIsCancelModalOpen(false)}
        title={`Conciliar Cancelación SAT: ${props.selectedXml?.uuid || ''}`}
      >
        <div className="space-y-4 text-xs">
          <VortexInput
            label="Fecha Cancelación SAT"
            type="date"
            value={props.cancelDate}
            onChange={val => props.setCancelDate(val)}
          />
          <VortexTextarea
            label="Motivo / Justificación SAT"
            rows={2}
            value={props.cancelReason}
            onChange={val => props.setCancelReason(val)}
          />
          <div className="flex justify-end gap-2 pt-2 border-t">
            <VortexButton variant="secondary" onClick={() => props.setIsCancelModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="danger" onClick={props.handleReconcileCancellation}>
              
              {t('Confirmar Cancelación')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
