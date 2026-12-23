import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
} from '../../components/vortex';
import { FiscalReconciliationItemDto } from '../../types/modular-engine';

interface FiscalAuditModalsProps {
  selectedItemDetail: FiscalReconciliationItemDto | null;
  setSelectedItemDetail: (item: FiscalReconciliationItemDto | null) => void;
  isDownloadModalOpen: boolean;
  setIsDownloadModalOpen: (open: boolean) => void;
  newRequestType: string;
  setNewRequestType: (val: string) => void;
  newDirection: string;
  setNewDirection: (val: string) => void;
  handleCreateDownloadRequest: () => void;
  isBlacklistModalOpen: boolean;
  setIsBlacklistModalOpen: (open: boolean) => void;
  newBlacklistRfc: string;
  setNewBlacklistRfc: (val: string) => void;
  newBlacklistLegalName: string;
  setNewBlacklistLegalName: (val: string) => void;
  newBlacklistType: string;
  setNewBlacklistType: (val: string) => void;
  newBlacklistSituation: string;
  setNewBlacklistSituation: (val: string) => void;
  handleRegisterBlacklist: () => void;
}

export const FiscalAuditModals = ({
  selectedItemDetail,
  setSelectedItemDetail,
  isDownloadModalOpen,
  setIsDownloadModalOpen,
  newRequestType,
  setNewRequestType,
  newDirection,
  setNewDirection,
  handleCreateDownloadRequest,
  isBlacklistModalOpen,
  setIsBlacklistModalOpen,
  newBlacklistRfc,
  setNewBlacklistRfc,
  newBlacklistLegalName,
  setNewBlacklistLegalName,
  newBlacklistType,
  setNewBlacklistType,
  newBlacklistSituation,
  setNewBlacklistSituation,
  handleRegisterBlacklist,
}: FiscalAuditModalsProps) => (
  <>
    {selectedItemDetail && (
      <VortexModal
        isOpen={true}
        onClose={() => setSelectedItemDetail(null)}
        title={<>Plan de Remediación Fiscal</>}
        maxWidthClass="max-w-lg"
      >
        <div className="space-y-3 text-xs">
          <div>
            <span className="text-[var(--vtx-textMuted)] block">UUID del Comprobante:</span>
            <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{selectedItemDetail.uuid}</span>
          </div>
          <div className="grid grid-cols-2 gap-2">
            <div>
              <span className="text-[var(--vtx-textMuted)] block">RFC Emisor:</span>
              <span className="font-mono font-semibold">{selectedItemDetail.issuerRfc}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Diagnóstico:</span>
              <span className="font-semibold text-[var(--vtx-semanticCritText)]">
                {selectedItemDetail.discrepancyType}
              </span>
            </div>
          </div>

          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)]">
            <span className="font-bold text-[var(--vtx-textPrimary)] block mb-1">
              Acción y Recomendación Legal:
            </span>
            <p className="text-[var(--vtx-textSecondary)] leading-relaxed">
              {selectedItemDetail.remediationRecommendation}
            </p>
          </div>
        </div>

        <div className="flex justify-end pt-3 border-t">
          <VortexButton variant="primary" onClick={() => setSelectedItemDetail(null)}>
            Entendido
          </VortexButton>
        </div>
      </VortexModal>
    )}

    {isDownloadModalOpen && (
      <VortexModal
        isOpen={true}
        onClose={() => setIsDownloadModalOpen(false)}
        title={<>Nueva Solicitud de Descarga SAT</>}
        maxWidthClass="max-w-md"
      >
        <div className="space-y-3 text-xs">
          <div>
            <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Tipo de Solicitud</label>
            <VortexSelect
              value={newRequestType}
              onChange={(val) => setNewRequestType(val)}
              options={[
                { value: 'METADATA', label: 'Metadatos de CFDI (TXT oficial)' },
                { value: 'CFDI_XML', label: 'Comprobantes CFDI Completos (Paquete XML)' },
              ]}
            />
          </div>

          <div>
            <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Sentido de Comprobantes
            </label>
            <VortexSelect
              value={newDirection}
              onChange={(val) => setNewDirection(val)}
              options={[
                { value: 'RECIBIDOS', label: 'Recibidos (Proveedores / Compras)' },
                { value: 'EMITIDOS', label: 'Emitidos (Facturas / Carta Porte)' },
              ]}
            />
          </div>

          <div className="p-3 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-lg text-[11px]">
            La solicitud se firmará digitalmente con el certificado de la empresa activa y se enviará al WebService del SAT.
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton variant="secondary" onClick={() => setIsDownloadModalOpen(false)}>
            Cancelar
          </VortexButton>
          <VortexButton variant="primary" onClick={handleCreateDownloadRequest}>
            Enviar Solicitud SAT
          </VortexButton>
        </div>
      </VortexModal>
    )}

    {isBlacklistModalOpen && (
      <VortexModal
        isOpen={true}
        onClose={() => setIsBlacklistModalOpen(false)}
        title={<>Registrar Incidencia DOF Art. 69 / 69-B</>}
        maxWidthClass="max-w-md"
      >
        <div className="space-y-3 text-xs">
          <div>
            <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">
              RFC del Contribuyente
            </label>
            <VortexInput
              placeholder="RFC oficial a 12 o 13 posiciones"
              value={newBlacklistRfc}
              onChange={(val) => setNewBlacklistRfc(val.toUpperCase())}
              className="font-mono font-semibold"
            />
          </div>

          <div>
            <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Razón Social</label>
            <VortexInput
              placeholder="Denominación o razón social oficial"
              value={newBlacklistLegalName}
              onChange={(val) => setNewBlacklistLegalName(val)}
            />
          </div>

          <div className="grid grid-cols-2 gap-2">
            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Tipo de Supuesto</label>
              <VortexSelect
                value={newBlacklistType}
                onChange={(val) => setNewBlacklistType(val)}
                options={[
                  { value: 'ART_69B_EFOS', label: 'Art. 69-B (EFOS)' },
                  { value: 'ART_69_NO_LOCALIZADOS', label: 'Art. 69 (No Localizado)' },
                  { value: 'ART_69_CONDONADOS', label: 'Art. 69 (Condonado)' },
                ]}
                size="xs"
              />
            </div>

            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Situación Jurídica</label>
              <VortexSelect
                value={newBlacklistSituation}
                onChange={(val) => setNewBlacklistSituation(val)}
                options={[
                  { value: 'PRESUNTO', label: 'Presunto' },
                  { value: 'DEFINITIVO', label: 'Definitivo' },
                  { value: 'DESVIRTUADO', label: 'Desvirtuado' },
                ]}
                size="xs"
              />
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton variant="secondary" onClick={() => setIsBlacklistModalOpen(false)}>
            Cancelar
          </VortexButton>
          <VortexButton variant="primary" onClick={handleRegisterBlacklist}>
            Guardar en Padrón
          </VortexButton>
        </div>
      </VortexModal>
    )}
  </>
);
