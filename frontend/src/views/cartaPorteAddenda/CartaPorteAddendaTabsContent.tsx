import {
  DownloadCloud,
  CheckCircle2,
  Plus,
} from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import {
  CartaPorteDocumentDto,
  CorporateAddendaLayoutConfigDto,
  ThirdPartyCartaPorteValidationDto,
  MassDownloadPackageDto,
} from '../../types/modular-engine';
import { CartaPorteAddendaTab } from './types';
import {
  getDocumentsColumns,
  cargoItemsColumns,
  getThirdPartyColumns,
} from './cartaPorteAddendaColumns';
import { CartaPorteDetailCard } from './CartaPorteDetailCard';

interface CartaPorteAddendaTabsContentProps {
  activeTab: CartaPorteAddendaTab;
  loading: boolean;
  documents: CartaPorteDocumentDto[];
  selectedDocument: CartaPorteDocumentDto | null;
  setSelectedDocument: (doc: CartaPorteDocumentDto | null) => void;
  thirdPartyValidations: ThirdPartyCartaPorteValidationDto[];
  addendaLayouts: CorporateAddendaLayoutConfigDto[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;
  cfdiTypeFilter: string;
  setCfdiTypeFilter: (type: string) => void;
  loadData: () => Promise<void>;
  handleStamp: (id: number) => void;
  handleApproveThirdParty: (id: number) => void;
  onOpenCancel: (doc: CartaPorteDocumentDto) => void;
  onOpenAddCargo: () => void;
  onOpenAddStop: () => void;
  onOpenAddenda: () => void;
  onOpenValidateThirdParty: () => void;
  onOpenMassDownload: () => void;
  downloadResult: MassDownloadPackageDto | null;
}

export const CartaPorteAddendaTabsContent = ({
  activeTab,
  loading,
  documents,
  selectedDocument,
  setSelectedDocument,
  thirdPartyValidations,
  addendaLayouts,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  cfdiTypeFilter,
  setCfdiTypeFilter,
  loadData,
  handleStamp,
  handleApproveThirdParty,
  onOpenCancel,
  onOpenAddCargo,
  onOpenAddStop,
  onOpenAddenda,
  onOpenValidateThirdParty,
  onOpenMassDownload,
  downloadResult,
}: CartaPorteAddendaTabsContentProps) => {
  const { t } = useVortexI18n();
  const documentsColumns = getDocumentsColumns(handleStamp, onOpenCancel);
  const thirdPartyColumns = getThirdPartyColumns(handleApproveThirdParty);

  return (
    <>
      {activeTab === 'cartas-porte' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2 bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
              <h2 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">Comprobantes Carta Porte 3.1</h2>

              <div className="flex items-center gap-2 w-full sm:w-auto">
                <div className="flex-1 sm:w-60">
                  <VortexInput
                    placeholder={t('Folio, UUID, Cliente...')}
                    value={searchTerm}
                    onChange={(val) => setSearchTerm(val)}
                    onKeyDown={(e) => e.key === 'Enter' && loadData()}
                    size="sm"
                  />
                </div>

                <div className="w-40">
                  <VortexSelect
                    value={statusFilter}
                    onChange={(val) => setStatusFilter(val)}
                    options={[
                      { value: '', label: 'Todos los Estados' },
                      { value: 'Borrador', label: 'Borrador' },
                      { value: 'Timbrada', label: 'Timbrada' },
                      { value: 'Cancelada', label: 'Cancelada' },
                    ]}
                    size="sm"
                  />
                </div>

                <div className="w-40">
                  <VortexSelect
                    value={cfdiTypeFilter}
                    onChange={(val) => setCfdiTypeFilter(val)}
                    options={[
                      { value: '', label: 'Todos los Tipos CFDI' },
                      { value: 'Ingreso', label: 'Ingreso' },
                      { value: 'Traslado', label: 'Traslado' },
                    ]}
                    size="sm"
                  />
                </div>

                {loading && <VortexSpinner size="sm" />}
              </div>
            </div>

            <VortexDataTable
              columns={documentsColumns}
              data={documents}
              keyExtractor={(doc) => doc.id}
              onRowClick={(doc) => setSelectedDocument(doc)}
              emptyMessage="No se encontraron Cartas Porte con los filtros seleccionados."
            />
          </div>

          <CartaPorteDetailCard
            selectedDocument={selectedDocument}
            onOpenAddCargo={onOpenAddCargo}
            onOpenAddStop={onOpenAddStop}
            onOpenAddenda={onOpenAddenda}
          />
        </div>
      )}

      {activeTab === 'mercancias' && (
        <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Mercancías de la Carta Porte {selectedDocument ? `${selectedDocument.series}-${selectedDocument.folio}` : ''}
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Catálogo SAT Productos y Servicios Carta Porte, Claves STCC, Peso en Toneladas y Clasificación HazMat NOM-002-SCT
              </p>
            </div>

            {selectedDocument && selectedDocument.status === 'Borrador' && (
              <VortexButton
                size="sm"
                icon={Plus}
                onClick={onOpenAddCargo}
              >
                
                {t('Agregar Partida')}
              </VortexButton>
            )}
          </div>

          <VortexDataTable
            columns={cargoItemsColumns}
            data={selectedDocument?.cargoItems || []}
            keyExtractor={(item) => item.id}
            emptyMessage="No hay partidas de mercancía registradas para esta Carta Porte."
          />
        </div>
      )}

      {activeTab === 'addendas' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2 bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-4">
            <h2 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">Plantillas de Addendas Corporativas Homologadas</h2>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Esquemas B2B integrados para validación automática antes de timbrado fiscal y entrega a cadenas comerciales
            </p>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              {addendaLayouts.map((layout) => (
                <div key={layout.id} className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)] space-y-2">
                  <div className="flex justify-between items-start">
                    <span className="font-semibold text-[var(--vtx-textPrimary)] text-xs">{layout.customerName}</span>
                    <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
                      {layout.addendaType}
                    </span>
                  </div>
                  <div className="text-[11px] text-[var(--vtx-textMuted)] space-y-0.5">
                    <div>{t('RFC:')} <span className="text-[var(--vtx-textPrimary)]">{layout.customerRfc}</span></div>
                    <div>Proveedor Clave: <span className="text-[var(--vtx-textPrimary)]">{layout.defaultVendorCode}</span></div>
                    <div>Schema: <span className="font-mono text-[var(--vtx-textSecondary)] text-[10px] truncate block">{layout.xmlSchemaNamespace}</span></div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-3">
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Addenda en Documento Activo</h3>
            {selectedDocument?.corporateAddenda ? (
              <div className="space-y-3 text-xs">
                <div className="bg-[var(--vtx-semanticCritBg)] p-3 rounded-xl border border-[var(--vtx-semanticCritBorder)] space-y-1">
                  <span className="text-[10px] uppercase font-semibold text-[var(--vtx-semanticCritText)]">Tipo de Addenda</span>
                  <div className="text-[var(--vtx-semanticCritText)] font-bold">{selectedDocument.corporateAddenda.addendaType}</div>
                  <div className="text-[10px] text-[var(--vtx-semanticCritText)]">P.O.: {selectedDocument.corporateAddenda.purchaseOrderNumber} | Prov: {selectedDocument.corporateAddenda.vendorNumber}</div>
                </div>

                <div className="bg-[var(--vtx-bgCanvas)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
                  <span className="text-[10px] text-[var(--vtx-textMuted)] uppercase font-semibold block mb-1">Payload XML Inyectado</span>
                  <pre className="font-mono text-[10px] text-[var(--vtx-semanticOkText)] overflow-x-auto whitespace-pre-wrap select-all max-h-48">
                    {selectedDocument.corporateAddenda.rawAddendaXml}
                  </pre>
                </div>

                <div className="flex items-center gap-2 text-[var(--vtx-semanticOkText)] text-xs">
                  <CheckCircle2 className="w-4 h-4" />
                  <span>{selectedDocument.corporateAddenda.validationMessage}</span>
                </div>
              </div>
            ) : (
              <div className="py-8 text-center text-[var(--vtx-textMuted)] text-xs">
                Este documento no tiene addenda corporativa inyectada.
              </div>
            )}
          </div>
        </div>
      )}

      {activeTab === 'proveedores' && (
        <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Validación de Cartas Porte de Transportistas Proveedores
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Auditoría fiscal de retención del 4% de IVA (LIVA Art. 1-A Fracc. II-c) y verificación SAT 3.1 para dispersión CxP
              </p>
            </div>

            <VortexButton
              size="sm"
              icon={Plus}
              onClick={onOpenValidateThirdParty}
            >
              Validar CFDI Proveedor
            </VortexButton>
          </div>

          <VortexDataTable
            columns={thirdPartyColumns}
            data={thirdPartyValidations}
            keyExtractor={(val) => val.id}
            emptyMessage="No hay validaciones registradas."
          />
        </div>
      )}

      {activeTab === 'descarga-masiva' && (
        <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-2xl border border-[var(--vtx-borderDefault)] space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">Descarga Masiva de CFDI con Complemento Carta Porte 3.1</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Exportación en lote de archivos XML oficiales, representaciones impresas PDF y acuses de timbrado SAT
              </p>
            </div>

            <VortexButton
              size="sm"
              icon={DownloadCloud}
              onClick={onOpenMassDownload}
            >
              Generar Paquete ZIP
            </VortexButton>
          </div>

          {downloadResult && (
            <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] p-4 rounded-xl flex items-center justify-between">
              <div className="flex items-center gap-3">
                <div className="p-2 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-lg">
                  <CheckCircle2 className="w-5 h-5" />
                </div>
                <div>
                  <div className="text-xs font-bold text-[var(--vtx-semanticOkText)]">
                    Paquete {downloadResult.zipArchiveFileName} generado exitosamente
                  </div>
                  <div className="text-[11px] text-[var(--vtx-semanticOkText)]">
                    {downloadResult.totalDocumentsFound} comprobantes ({downloadResult.xmlCount} XML, {downloadResult.pdfCount} PDF, {downloadResult.acusesSatCount} Acuses SAT)
                  </div>
                </div>
              </div>

              <VortexButton
                size="sm"
                icon={DownloadCloud}
                onClick={() => window.open(downloadResult.downloadUrl, '_blank')}
              >
                Descargar ZIP
              </VortexButton>
            </div>
          )}
        </div>
      )}
    </>
  );
};
