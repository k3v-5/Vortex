import { Package, Truck, FileCode } from 'lucide-react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { CartaPorteDocumentDto } from '../../types/modular-engine';

interface CartaPorteDetailCardProps {
  selectedDocument: CartaPorteDocumentDto | null;
  onOpenAddCargo: () => void;
  onOpenAddStop: () => void;
  onOpenAddenda: () => void;
}

export const CartaPorteDetailCard = ({
  selectedDocument,
  onOpenAddCargo,
  onOpenAddStop,
  onOpenAddenda,
}: CartaPorteDetailCardProps) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-4">
      {selectedDocument ? (
        <>
          <div className="flex justify-between items-start border-b border-[var(--vtx-borderDefault)] pb-3">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                Detalle de Carta Porte {selectedDocument.series}-{selectedDocument.folio}
              </h3>
              <p className="text-[11px] text-[var(--vtx-textMuted)]">Versión CPP {selectedDocument.versionCpp} SAT</p>
            </div>
            <span
              className={`px-2.5 py-0.5 rounded-full text-xs font-semibold border ${
                selectedDocument.status === 'Timbrada'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : selectedDocument.status === 'Cancelada'
                  ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
                  : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] border-[var(--vtx-borderStrong)]'
              }`}
            >
              {selectedDocument.status}
            </span>
          </div>

          <div className="space-y-2.5 text-xs">
            <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)] space-y-1">
              <span className="text-[var(--vtx-textMuted)] text-[10px] font-semibold uppercase tracking-wider block">
                IdCCP Mandatorio SAT 3.1
              </span>
              <span className="font-mono text-[11px] text-brand-300 select-all block break-all">
                {selectedDocument.idCCP}
              </span>
            </div>

            {selectedDocument.satUuid && (
              <div className="bg-[var(--vtx-semanticOkBg)] p-3 rounded-xl border border-[var(--vtx-semanticOkBorder)] space-y-1">
                <span className="text-[var(--vtx-semanticOkText)] text-[10px] font-semibold uppercase tracking-wider block">
                  Folio Fiscal SAT (UUID)
                </span>
                <span className="font-mono text-[11px] text-[var(--vtx-semanticOkText)] select-all block break-all">
                  {selectedDocument.satUuid}
                </span>
                <span className="text-[10px] text-[var(--vtx-semanticOkText)] block">
                  Certificado: {selectedDocument.satCertificateNumber} | PAC: {selectedDocument.pacProvider}
                </span>
              </div>
            )}

            <div className="grid grid-cols-2 gap-2">
              <div className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-xl border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)] text-[10px] block">Vehículo / Placas</span>
                <span className="text-[var(--vtx-textPrimary)] font-semibold">{selectedDocument.vehicleConfigurationCode} - {selectedDocument.vehicleLicensePlate}</span>
              </div>
              <div className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-xl border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)] text-[10px] block">{t('Remolque')}</span>
                <span className="text-[var(--vtx-textPrimary)] font-semibold">{selectedDocument.trailerLicensePlate || 'Sin remolque'}</span>
              </div>
            </div>

            <div className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-xl border border-[var(--vtx-borderDefault)]">
              <span className="text-[var(--vtx-textMuted)] text-[10px] block">Operador Certificado</span>
              <span className="text-[var(--vtx-textPrimary)] font-semibold">{selectedDocument.driverFullName}</span>
              <div className="text-[10px] text-[var(--vtx-textMuted)]">{selectedDocument.driverRfc} | Lic: {selectedDocument.driverLicenseNumber}</div>
            </div>

            <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex flex-wrap gap-2">
              {selectedDocument.status === 'Borrador' && (
                <>
                  <VortexButton
                    size="sm"
                    icon={Package}
                    onClick={onOpenAddCargo}
                  >
                    + Mercancía
                  </VortexButton>
                  <VortexButton
                    size="sm"
                    variant="secondary"
                    icon={Truck}
                    onClick={onOpenAddStop}
                  >
                    + Parada
                  </VortexButton>
                </>
              )}

              <VortexButton
                size="sm"
                variant="secondary"
                icon={FileCode}
                onClick={onOpenAddenda}
                className="w-full"
              >
                
                {t('Inyectar Addenda Corporativa')}
              </VortexButton>
            </div>
          </div>
        </>
      ) : (
        <div className="py-12 text-center text-[var(--vtx-textMuted)] text-xs">
          Selecciona una Carta Porte de la lista para ver su trazabilidad y detalles fiscales.
        </div>
      )}
    </div>
  );
};
