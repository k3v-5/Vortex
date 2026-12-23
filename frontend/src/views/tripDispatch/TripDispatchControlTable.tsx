import React, { useState, useMemo } from 'react';
import { Eye, CheckCircle, Clock } from 'lucide-react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  TripDispatchAuthorizationDto,
  TripDispatchStatusEnum,
} from '../../types/modular-engine';

interface TripDispatchControlTableProps {
  dispatches: TripDispatchAuthorizationDto[];
  onViewDetail: (item: TripDispatchAuthorizationDto) => void;
  onAuthorize: (item: TripDispatchAuthorizationDto) => void;
  onRelease: (item: TripDispatchAuthorizationDto) => void;
  getStatusBadge: (status: TripDispatchStatusEnum) => React.ReactNode;
  formatDateTime: (dateStr?: string | null) => string;
}

export const TripDispatchControlTable: React.FC<TripDispatchControlTableProps> = ({
  dispatches,
  onViewDetail,
  onAuthorize,
  onRelease,
  getStatusBadge,
  formatDateTime,
}) => {
  const { t } = useVortexI18n();
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('ALL');

  const filteredDispatches = useMemo(() => {
    return dispatches.filter((d) => {
      const matchSearch =
        d.dispatchFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.tractorUnitCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.routeOrigin.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.routeDestination.toLowerCase().includes(searchTerm.toLowerCase());

      const matchStatus =
        statusFilter === 'ALL' || d.status.toString() === statusFilter;

      return matchSearch && matchStatus;
    });
  }, [dispatches, searchTerm, statusFilter]);

  const dispatchesColumns: VortexDataTableColumn<TripDispatchAuthorizationDto>[] = [
    {
      header: 'Folio Despacho',
      render: (item) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{item.dispatchFolio}</span>
      ),
    },
    {
      header: 'Pedido / Asignación',
      render: (item) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{item.freightOrderFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{item.assignmentOrderFolio}</div>
        </div>
      ),
    },
    {
      header: 'Operador & Unidad',
      render: (item) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{item.driverFullName}</div>
          <div className="text-xs font-mono text-[var(--vtx-textMuted)]">
            Tracto: {item.tractorUnitCode} | Rem: {item.trailer1Code}
          </div>
        </div>
      ),
    },
    {
      header: 'Ruta (Origen → Destino)',
      render: (item) => (
        <div className="flex items-center gap-1 text-[var(--vtx-textSecondary)] font-medium">
          <span>{item.routeOrigin}</span>
          <span className="text-[var(--vtx-textMuted)]">→</span>
          <span>{item.routeDestination}</span>
        </div>
      ),
    },
    {
      header: 'Salida Programada',
      render: (item) => (
        <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">
          {formatDateTime(item.scheduledDepartureTimeUtc)}
        </span>
      ),
    },
    {
      header: 'Carta Porte / UUID',
      render: (item) => (
        <div>
          {item.cartaPorteInvoiced ? (
            <div className="text-[var(--vtx-semanticOkText)] font-medium text-xs flex items-center gap-1">
              <CheckCircle className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" />
              <span>Timbrada SAT</span>
            </div>
          ) : (
            <div className="text-[var(--vtx-semanticWarnText)] font-medium text-xs flex items-center gap-1">
              <Clock className="w-3.5 h-3.5 text-[var(--vtx-semanticWarnText)]" />
              <span>{t('En Proceso')}</span>
            </div>
          )}
          {item.cartaPorteFiscalUuid && (
            <div
              className="text-[10px] font-mono text-[var(--vtx-textMuted)] truncate max-w-[120px]"
              title={item.cartaPorteFiscalUuid}
            >
              {item.cartaPorteFiscalUuid}
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (item) => getStatusBadge(item.status),
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (item) => (
        <div className="flex items-center justify-end gap-1">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onViewDetail(item)}
            title="Ver Expediente"
          >
            <Eye className="w-3.5 h-3.5 inline mr-1" />
            
            {t('Detalle')}
          </VortexButton>
          {item.status === TripDispatchStatusEnum.PendienteDocumentacion && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onAuthorize(item)}
              title={t('Autorizar Despacho')}
            >
              
              {t('Autorizar')}
            </VortexButton>
          )}
          {item.status === TripDispatchStatusEnum.ListoParaDespacho && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onRelease(item)}
              title={t('Dar Salida en Caseta')}
            >
              Dar Salida
            </VortexButton>
          )}
        </div>
      ),
    },
  ];

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
        <div className="flex-1 max-w-md">
          <VortexInput
            value={searchTerm}
            onChange={(val) => setSearchTerm(val)}
            placeholder={t('Buscar por folio, operador, tracto o ruta...')}
          />
        </div>

        <div className="flex items-center gap-2">
          <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase">{t('Estatus:')}</span>
          <div className="w-56">
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: 'ALL', label: 'Todos los Estatus' },
                {
                  value: TripDispatchStatusEnum.PendienteDocumentacion.toString(),
                  label: 'Pendiente Docs',
                },
                {
                  value: TripDispatchStatusEnum.ListoParaDespacho.toString(),
                  label: 'Listo para Despacho',
                },
                {
                  value: TripDispatchStatusEnum.DespachadoEnRuta.toString(),
                  label: 'En Ruta',
                },
                {
                  value: TripDispatchStatusEnum.RetenidoEnCaseta.toString(),
                  label: 'Retenido en Caseta',
                },
              ]}
            />
          </div>
        </div>
      </div>

      <VortexDataTable
        columns={dispatchesColumns}
        data={filteredDispatches}
        emptyMessage="No se encontraron bitácoras de despacho para el filtro seleccionado."
      />
    </div>
  );
};
