import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreditNoteSummary,
  PaymentReceiptSummary,
  CollectionForecastItem,
} from '../../types/modular-engine';
import { CreditNoteAndRepTab } from './creditNoteAndRepTypes';

interface CreditNoteAndRepTabsProps {
  activeTab: CreditNoteAndRepTab;
  searchTerm: string;
  setSearchTerm: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  onOpenNewNote: () => void;
  onOpenNewReceipt: () => void;
  filteredNotes: CreditNoteSummary[];
  creditNotes: CreditNoteSummary[];
  paymentReceipts: PaymentReceiptSummary[];
  forecastItems: CollectionForecastItem[];
  noteColumns: any[];
  applicationColumns: any[];
  receiptColumns: any[];
  forecastColumns: any[];
}

export function CreditNoteAndRepTabs({
  activeTab,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  onOpenNewNote,
  onOpenNewReceipt,
  filteredNotes,
  creditNotes,
  paymentReceipts,
  forecastItems,
  noteColumns,
  applicationColumns,
  receiptColumns,
  forecastColumns,
}: CreditNoteAndRepTabsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="mt-5">
      {activeTab === 'notes' && (
        <div>
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 mb-4">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-80">
                <VortexInput
                  placeholder={t('Buscar por folio, cliente, RFC o UUID SAT...')}
                  value={searchTerm}
                  onChange={(val) => setSearchTerm(val)}
                />
              </div>
              <div className="w-56">
                <VortexSelect
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(val)}
                  options={[
                    { value: 'TODOS', label: 'Todos los Estatus' },
                    { value: 'STAMPED', label: 'Timbradas SAT' },
                    { value: 'DRAFT', label: 'Borradores' },
                    { value: 'REQUIRES_APPROVAL', label: 'Requiere Autorización Dual' },
                  ]}
                />
              </div>
            </div>

            <div className="flex items-center gap-2.5 w-full sm:w-auto justify-end">
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={onOpenNewNote}
              >
                Nueva Nota de Crédito (Egreso)
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={filteredNotes}
            columns={noteColumns}
            emptyMessage={t('No se encontraron notas de crédito registradas para la empresa seleccionada.')}
          />
        </div>
      )}

      {activeTab === 'applications' && (
        <div className="space-y-4">
          <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span>📉</span>
                Notas de Crédito y Saldos Disponibles
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
                Consulta de notas de crédito CFDI 4.0 tipo Egreso con saldo aplicable a facturas de flete.
              </p>
            </div>
          </div>

          <VortexDataTable
            data={creditNotes}
            columns={applicationColumns}
            emptyMessage={t('No hay aplicaciones registradas en este período.')}
          />
        </div>
      )}

      {activeTab === 'receipts' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span>🏦</span>
                Complementos de Recepción de Pagos SAT 2.0 (REP / Tipo 'P')
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
                Emisión de CFDI con nodo Pagos20 amparando cobros bancarios, desglosando impuestos causados y proporcionales.
              </p>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenNewReceipt}
            >
              Nuevo Complemento REP 2.0
            </VortexButton>
          </div>

          <VortexDataTable
            data={paymentReceipts}
            columns={receiptColumns}
            emptyMessage="No hay complementos de pago registrados para la empresa seleccionada."
          />
        </div>
      )}

      {activeTab === 'forecast' && (
        <div className="space-y-4">
          <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span>📊</span>
                Pronóstico de Cobranza & Monitoreo de Antigüedad de Saldos
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
                Cálculo continuo del saldo insoluto neto: [Total Facturado] - [Notas de Crédito Aplicadas] - [Cobros REP].
              </p>
            </div>
          </div>

          <VortexDataTable
            data={forecastItems}
            columns={forecastColumns}
            emptyMessage={t('No hay registros de pronóstico activos para esta empresa.')}
          />
        </div>
      )}

      {activeTab === 'sat-concepts' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
              <span>🏷️</span>
              Conceptos Estandarizados de Nota de Crédito (SAT)
            </h3>
            <ul className="space-y-2.5 text-xs text-[var(--vtx-textSecondary)]">
              <li className="p-2.5 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <div className="font-semibold text-[var(--vtx-textPrimary)]">Descuento Comercial (CommercialDiscount)</div>
                <div className="text-[var(--vtx-textMuted)] mt-0.5">{t('Bonificación acordada por volumen, fidelidad o pronto pago pactado con el cliente.')}</div>
              </li>
              <li className="p-2.5 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <div className="font-semibold text-[var(--vtx-textPrimary)]">{t('Rechazo o Devolución de Flete (FreightRejectionOrReturn)')}</div>
                <div className="text-[var(--vtx-textMuted)] mt-0.5">{t('Cancelación de maniobras o flete rechazado en rampa de descarga o planta destino.')}</div>
              </li>
              <li className="p-2.5 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <div className="font-semibold text-[var(--vtx-textPrimary)]">Ajuste de Tarifa Acordada (AgreedRateAdjustment)</div>
                <div className="text-[var(--vtx-textMuted)] mt-0.5">{t('Corrección de importe por diferencia de kilometraje o cotización convenida por contrato.')}</div>
              </li>
              <li className="p-2.5 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <div className="font-semibold text-[var(--vtx-textPrimary)]">{t('Compensación por Mermas / Siniestro (DamageOrShortageCompensation)')}</div>
                <div className="text-[var(--vtx-textMuted)] mt-0.5">{t('Deducción convenida por faltantes de bultos o averías de carga no cubiertas por seguro.')}</div>
              </li>
              <li className="p-2.5 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <div className="font-semibold text-[var(--vtx-textPrimary)]">{t('Corrección de Error en Facturación (InvoiceErrorCorrection)')}</div>
                <div className="text-[var(--vtx-textMuted)] mt-0.5">{t('Ajuste parcial por conceptos facturados indebidamente sin requerir cancelación total.')}</div>
              </li>
            </ul>
          </div>

          <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
              <span>🛡️</span>
              Matriz de Reglas y Políticas Corporativas
            </h3>
            <div className="space-y-3 text-xs text-[var(--vtx-textSecondary)]">
              <div className="p-3 rounded-lg bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)]">
                <div className="font-bold text-[var(--vtx-semanticCryoText)]">{t('1. Retención 4% de IVA en Notas de Crédito de Transporte')}</div>
                <div className="text-[var(--vtx-textSecondary)] mt-1">
                  Conforme al Art. 1-A fracción II inciso c de la Ley del IVA, las notas de crédito que disminuyan fletes terrestres deben reflejar la reversión proporcional de la retención del 4%.
                </div>
              </div>

              <div className="p-3 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)]">
                <div className="font-bold text-[var(--vtx-semanticCritText)]">{t('2. Regla de Autorización Dual de Nota de Crédito')}</div>
                <div className="text-[var(--vtx-textSecondary)] mt-1">
                  En regímenes de control estricto, toda nota de crédito cuyo monto total supere los <strong>$10,000 MXN</strong> requiere aprobación obligatoria de Finanzas y Dirección antes de permitir el timbrado SAT.
                </div>
              </div>

              <div className="p-3 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)]">
                <div className="font-bold text-[var(--vtx-semanticOkText)]">3. Complementos REP 2.0 y Parcialidades</div>
                <div className="text-[var(--vtx-textSecondary)] mt-1">
                  Todo cobro registrado emite el nodo DoctoRelacionado con IdDocumento (UUID), Número de Parcialidad consecutivo, Importe Saldo Anterior, Importe Pagado e Importe Saldo Insoluto.
                </div>
              </div>

              <div className="p-3 rounded-lg bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)]">
                <div className="font-bold text-[var(--vtx-semanticCryoText)]">{t('4. Tolerancia y Conmutación PAC Failover')}</div>
                <div className="text-[var(--vtx-textSecondary)] mt-1">
                  Si el PAC primario no responde o acumula 2 fallas consecutivas, el motor conmuta automáticamente al PAC secundario sin intervención manual del usuario.
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
