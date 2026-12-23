import React from 'react';
import {
  VortexTabs,
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import {
  FileCheck as FileCheckIcon,
  ShieldAlert as ShieldAlertIcon,
  MapPin as MapPinIcon,
  Navigation as NavigationIcon,
  Package as PackageIcon,
  QrCode as QrCodeIcon,
  Plus as PlusIcon,
  ExternalLink as ExternalLinkIcon,
} from 'lucide-react';
import {
  CartaPorte31ComprobanteDto,
  CartaPorteCancellationLogDto,
  CartaPorteActiveTab,
  AddCartaPorteLocationDto,
  AddCartaPorteGoodItemDto,
  AddCartaPorteStretchDto,
} from './cartaPorte31Types';
import { getStatusBadge } from './cartaPorte31Columns';
import { CartaPorte31ComprobantesTab } from './CartaPorte31ComprobantesTab';

interface CartaPorte31TabsProps {
  activeTab: CartaPorteActiveTab;
  setActiveTab: (tab: CartaPorteActiveTab) => void;
  filterText: string;
  setFilterText: (text: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;
  handleSearch: () => void;
  comprobantes: CartaPorte31ComprobanteDto[];
  comprobantesColumns: any[];
  selectedComprobante: CartaPorte31ComprobanteDto | null;
  setSelectedComprobante: (c: CartaPorte31ComprobanteDto) => void;
  locationsColumns: any[];
  goodsColumns: any[];
  stretchesColumns: any[];
  cancellationsColumns: any[];
  cancellationLogs: CartaPorteCancellationLogDto[];
  setShowAddLocationModal: (open: boolean) => void;
  setLocationForm: React.Dispatch<React.SetStateAction<AddCartaPorteLocationDto>>;
  locationForm: AddCartaPorteLocationDto;
  setShowAddGoodModal: (open: boolean) => void;
  setGoodForm: React.Dispatch<React.SetStateAction<AddCartaPorteGoodItemDto>>;
  goodForm: AddCartaPorteGoodItemDto;
  setShowAddStretchModal: (open: boolean) => void;
  setStretchForm: React.Dispatch<React.SetStateAction<AddCartaPorteStretchDto>>;
  stretchForm: AddCartaPorteStretchDto;
}

export const CartaPorte31Tabs: React.FC<CartaPorte31TabsProps> = ({
  activeTab,
  setActiveTab,
  filterText,
  setFilterText,
  statusFilter,
  setStatusFilter,
  handleSearch,
  comprobantes,
  comprobantesColumns,
  selectedComprobante,
  setSelectedComprobante,
  locationsColumns,
  goodsColumns,
  stretchesColumns,
  cancellationsColumns,
  cancellationLogs,
  setShowAddLocationModal,
  setLocationForm,
  locationForm,
  setShowAddGoodModal,
  setGoodForm,
  goodForm,
  setShowAddStretchModal,
  setStretchForm,
  stretchForm,
}) => {
  return (
    <div className="bg-[color:var(--vtx-bgElevated)] rounded-xl shadow-xs border border-[color:var(--vtx-borderDefault)] overflow-hidden">
      <VortexTabs
        tabs={[
          { id: 'comprobantes', label: 'Catálogo de Comprobantes', icon: FileCheckIcon },
          { id: 'timbrado', label: 'Mesa de Timbrado SAT & PAC', icon: QrCodeIcon },
          { id: 'ubicaciones', label: 'Multi-Ubicaciones & Ruta', icon: MapPinIcon },
          { id: 'mercancias', label: 'Mercancías & HazMat SAT', icon: PackageIcon },
          { id: 'tramos', label: 'Editor de Tramos Federales', icon: NavigationIcon },
          { id: 'cancelaciones', label: 'Auditoría de Cancelaciones', icon: ShieldAlertIcon },
        ]}
        activeTab={activeTab}
        onChange={(tab) => setActiveTab(tab as CartaPorteActiveTab)}
      />

      <div className="p-6">
        {activeTab === 'comprobantes' && (
          <CartaPorte31ComprobantesTab
            filterText={filterText}
            setFilterText={setFilterText}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            handleSearch={handleSearch}
            comprobantes={comprobantes}
            comprobantesColumns={comprobantesColumns}
            selectedComprobante={selectedComprobante}
            setSelectedComprobante={setSelectedComprobante}
          />
        )}

        {activeTab === 'timbrado' && (
          <div className="space-y-4">
            <div className="bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] rounded-xl p-5 shadow-xs">
              <h3 className="text-base font-bold text-[color:var(--vtx-textPrimary)] mb-2">
                Monitor de Timbrado Fiscal SAT y Certificados Digitales PAC
              </h3>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mb-4">
                Control de sellado criptográfico digital conforme a la especificación Anexo 20 CFDI 4.0 con Complemento Carta Porte 3.1.
              </p>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {comprobantes
                  .filter((c) => c.status === 'TimbradoSat' || c.status === 'ValidadoListoTimbrar' || c.status === 'ErrorTimbrado')
                  .map((c) => (
                    <div key={c.id} className="p-4 border border-[color:var(--vtx-borderDefault)] rounded-xl space-y-3 bg-[color:var(--vtx-bgSubtle)]">
                      <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                          <QrCodeIcon className="w-5 h-5 text-[color:var(--vtx-semanticCryoText)]" />
                          <span className="font-bold text-sm">{c.folio}</span>
                        </div>
                        {getStatusBadge(c.status)}
                      </div>

                      <div className="space-y-1.5 text-xs">
                        <div>
                          <span className="text-[color:var(--vtx-textMuted)]">UUID Fiscal: </span>
                          <span className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{c.pacUuid || 'Pendiente de emisión'}</span>
                        </div>
                        <div>
                          <span className="text-[color:var(--vtx-textMuted)]">IdCCP: </span>
                          <span className="font-mono text-[color:var(--vtx-textSecondary)]">{c.idCCP}</span>
                        </div>
                        <div>
                          <span className="text-[color:var(--vtx-textMuted)]">No. Certificado SAT: </span>
                          <span className="font-mono text-[color:var(--vtx-textSecondary)]">{c.pacCertificateNumber || '-'}</span>
                        </div>
                        <div>
                          <span className="text-[color:var(--vtx-textMuted)]">Fecha/Hora Timbrado: </span>
                          <span>{c.pacStampedAtUtc ? new Date(c.pacStampedAtUtc).toLocaleString('es-MX') : '-'}</span>
                        </div>

                        {c.satDigitalSeal && (
                          <div className="mt-2 pt-2 border-t border-[color:var(--vtx-borderDefault)]">
                            <span className="text-[color:var(--vtx-textMuted)] block mb-1">Sello Digital SAT (Control):</span>
                            <span className="font-mono text-[10px] break-all bg-[color:var(--vtx-bgElevated)] p-1.5 rounded block text-[color:var(--vtx-textPrimary)]">
                              {c.satDigitalSeal}
                            </span>
                          </div>
                        )}

                        {c.qrCodeData && (
                          <div className="mt-2">
                            <a
                              href={c.qrCodeData}
                              target="_blank"
                              rel="noopener noreferrer"
                              className="inline-flex items-center gap-1.5 text-[color:var(--vtx-semanticCryoText)] hover:underline text-xs font-semibold"
                            >
                              <ExternalLinkIcon className="w-3.5 h-3.5" />
                              Verificar en Portal Oficial SAT
                            </a>
                          </div>
                        )}
                      </div>
                    </div>
                  ))}
              </div>
            </div>
          </div>
        )}

        {activeTab === 'ubicaciones' && (
          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h3 className="text-base font-bold text-[color:var(--vtx-textPrimary)]">
                  Multi-Ubicaciones de Ruta (Orígenes, Escalas y Checkpoints)
                </h3>
                <p className="text-xs text-[color:var(--vtx-textMuted)]">
                  Secuencia cronológica y georreferenciación de paradas para el comprobante: {selectedComprobante?.folio || 'Seleccione uno'}
                </p>
              </div>

              {selectedComprobante && (
                <VortexButton
                  size="sm"
                  icon={PlusIcon}
                  onClick={() => {
                    setLocationForm({
                      ...locationForm,
                      cartaPorteComprobanteId: selectedComprobante.id,
                      sequenceNumber: (selectedComprobante.locations?.length || 0) + 1,
                    });
                    setShowAddLocationModal(true);
                  }}
                >
                  Agregar Escala / Checkpoint
                </VortexButton>
              )}
            </div>

            {selectedComprobante ? (
              <VortexDataTable
                columns={locationsColumns}
                data={selectedComprobante.locations || []}
                keyExtractor={(loc) => loc.id}
                emptyMessage="No hay paradas registradas para este comprobante."
              />
            ) : (
              <div className="p-8 text-center text-[color:var(--vtx-textMuted)] bg-[color:var(--vtx-bgElevated)] rounded-xl border border-[color:var(--vtx-borderDefault)]">
                Seleccione un comprobante para visualizar o configurar sus ubicaciones.
              </div>
            )}
          </div>
        )}

        {activeTab === 'mercancias' && (
          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h3 className="text-base font-bold text-[color:var(--vtx-textPrimary)]">
                  Catálogo de Mercancías & Materiales Peligrosos SAT
                </h3>
                <p className="text-xs text-[color:var(--vtx-textMuted)]">
                  Clasificación arancelaria, claves SAT ProdServ, pesos, volúmenes y especificaciones HazMat para {selectedComprobante?.folio}
                </p>
              </div>

              {selectedComprobante && (
                <VortexButton
                  size="sm"
                  icon={PlusIcon}
                  onClick={() => {
                    setGoodForm({
                      ...goodForm,
                      cartaPorteComprobanteId: selectedComprobante.id,
                    });
                    setShowAddGoodModal(true);
                  }}
                >
                  Agregar Mercancía SAT
                </VortexButton>
              )}
            </div>

            {selectedComprobante ? (
              <VortexDataTable
                columns={goodsColumns}
                data={selectedComprobante.goods || []}
                keyExtractor={(g) => g.id}
                emptyMessage="No hay mercancías registradas para este comprobante."
              />
            ) : (
              <div className="p-8 text-center text-[color:var(--vtx-textMuted)] bg-[color:var(--vtx-bgElevated)] rounded-xl border border-[color:var(--vtx-borderDefault)]">
                Seleccione un comprobante para visualizar sus mercancías.
              </div>
            )}
          </div>
        )}

        {activeTab === 'tramos' && (
          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h3 className="text-base font-bold text-[color:var(--vtx-textPrimary)]">
                  Tramos de Jurisdicción Federal y Control de Peajes
                </h3>
                <p className="text-xs text-[color:var(--vtx-textMuted)]">
                  Segmentación carretera SCT, tiempos de recorrido, peajes y ruta crítica para: {selectedComprobante?.folio}
                </p>
              </div>

              {selectedComprobante && (
                <VortexButton
                  size="sm"
                  icon={PlusIcon}
                  onClick={() => {
                    setStretchForm({
                      ...stretchForm,
                      cartaPorteComprobanteId: selectedComprobante.id,
                      stretchOrder: (selectedComprobante.highwayStretches?.length || 0) + 1,
                    });
                    setShowAddStretchModal(true);
                  }}
                >
                  Agregar Tramo Federal
                </VortexButton>
              )}
            </div>

            {selectedComprobante ? (
              <VortexDataTable
                columns={stretchesColumns}
                data={selectedComprobante.highwayStretches || []}
                keyExtractor={(s) => s.id}
                emptyMessage="No hay tramos federales configurados para este comprobante."
              />
            ) : (
              <div className="p-8 text-center text-[color:var(--vtx-textMuted)] bg-[color:var(--vtx-bgElevated)] rounded-xl border border-[color:var(--vtx-borderDefault)]">
                Seleccione un comprobante para configurar sus tramos carreteros.
              </div>
            )}
          </div>
        )}

        {activeTab === 'cancelaciones' && (
          <div className="space-y-4">
            <div className="bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] rounded-xl p-5 shadow-xs">
              <h3 className="text-base font-bold text-[color:var(--vtx-textPrimary)] mb-2">
                Bitácora Criptográfica de Cancelaciones SAT (Motivos 01 a 04)
              </h3>
              <p className="text-xs text-[color:var(--vtx-textMuted)] mb-4">
                Registro inmutable de cancelaciones fiscales ante el SAT con folios de control de acuse oficial.
              </p>

              <VortexDataTable
                columns={cancellationsColumns}
                data={cancellationLogs}
                keyExtractor={(log) => log.id}
                emptyMessage="No hay cancelaciones fiscales registradas en este periodo."
              />
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
