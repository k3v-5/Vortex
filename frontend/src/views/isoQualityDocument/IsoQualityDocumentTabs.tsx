import React from 'react';
import {
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  Search,
  Plus,
  Printer,
  ShieldCheck,
  CheckCircle,
  XCircle,
} from 'lucide-react';
import type {
  IsoQualityDocumentDto,
  IsoRetentionPolicyDto,
  IsoUncontrolledCopyDto,
  PersonnelChecklistDto,
  PersonnelChecklistItemDto,
  TripDocumentDto,
  DigitalAttachmentDto,
  DispatchAuditEvaluationDto,
} from '../../types/modular-engine';
import type { IsoQualityDocumentTabId } from './types';
import type { useIsoQualityDocumentColumns } from './IsoQualityDocumentColumns';
import type { useIsoQualityDocumentOperations } from './useIsoQualityDocumentOperations';

interface IsoQualityDocumentTabsProps {
  activeTab: IsoQualityDocumentTabId;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;
  filterEntityType: string;
  setFilterEntityType: (type: string) => void;
  documents: IsoQualityDocumentDto[];
  retentionPolicies: IsoRetentionPolicyDto[];
  uncontrolledCopies: IsoUncontrolledCopyDto[];
  checklists: PersonnelChecklistDto[];
  checklistItems: PersonnelChecklistItemDto[];
  tripDocuments: TripDocumentDto[];
  attachments: DigitalAttachmentDto[];
  dispatchEvaluation: DispatchAuditEvaluationDto | null;
  columns: ReturnType<typeof useIsoQualityDocumentColumns>;
  ops: ReturnType<typeof useIsoQualityDocumentOperations>;
}

export const IsoQualityDocumentTabs: React.FC<IsoQualityDocumentTabsProps> = ({
  activeTab,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  filterEntityType,
  setFilterEntityType,
  documents,
  retentionPolicies,
  uncontrolledCopies,
  checklists,
  checklistItems,
  tripDocuments,
  attachments,
  dispatchEvaluation,
  columns,
  ops,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'documentos') {
    return (
      <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] p-6 space-y-4">
        <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
          <div className="flex items-center gap-3 w-full sm:w-auto">
            <div className="w-64">
              <VortexInput
                leadingIcon={Search}
                placeholder={t('Buscar clave o título...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            <div className="w-48">
              <VortexSelect
                value={statusFilter}
                onChange={(val) => setStatusFilter(val)}
                options={[
                  { value: '', label: 'Todos los estatus' },
                  { value: 'Vigente', label: 'Vigente' },
                  { value: 'EnRevision', label: 'En Revisión' },
                  { value: 'Obsoleto', label: 'Obsoleto' },
                ]}
              />
            </div>
          </div>

          <VortexButton
            variant="primary"
            onClick={() => ops.setShowDocModal(true)}
            icon={Plus}
          >
            Nuevo Documento SGC
          </VortexButton>
        </div>

        <VortexDataTable
          columns={columns.documentColumns}
          data={documents.filter((doc) => {
            const matchesSearch =
              !searchTerm ||
              doc.documentCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
              doc.title.toLowerCase().includes(searchTerm.toLowerCase());
            const matchesStatus = !statusFilter || doc.status === statusFilter;
            return matchesSearch && matchesStatus;
          })}
          rowKey="id"
          emptyMessage="No se encontraron documentos registrados para esta empresa."
        />
      </div>
    );
  }

  if (activeTab === 'retencion') {
    return (
      <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] p-6 space-y-4">
        <div className="flex items-center justify-between">
          <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
            Reglas de Retención Legal y Archivo Histórico
          </h3>
          <VortexButton
            variant="primary"
            onClick={() => ops.setShowRetentionModal(true)}
            icon={Plus}
          >
            Nueva Regla de Retención
          </VortexButton>
        </div>

        <VortexDataTable
          columns={columns.retentionColumns}
          data={retentionPolicies}
          rowKey="id"
          emptyMessage="No hay reglas de retención configuradas."
        />
      </div>
    );
  }

  if (activeTab === 'copias') {
    return (
      <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] p-6 space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
              Bitácora de Copias No Controladas / Impresas
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Trazabilidad y marca de agua digital con hash de no-repudio para auditoría ISO 9001
            </p>
          </div>
          <VortexButton
            variant="primary"
            onClick={() => ops.setShowCopyModal(true)}
            icon={Printer}
          >
            Emitir Copia No Controlada
          </VortexButton>
        </div>

        <VortexDataTable
          columns={columns.uncontrolledCopyColumns}
          data={uncontrolledCopies}
          rowKey="id"
          emptyMessage="No se han emitido copias no controladas en el periodo."
        />
      </div>
    );
  }

  if (activeTab === 'checklists') {
    return (
      <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] p-6 space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
              Catálogo de Checklists de Documentación de Personal
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Requisitos documentales obligatorios para contratación y despacho de operadores y mecánicos
            </p>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {checklists.map((chk) => (
            <div
              key={chk.id}
              className="p-4 border border-[var(--vtx-borderDefault)] rounded-lg hover:border-[var(--vtx-accentPrimary)] transition"
            >
              <div className="flex items-center justify-between">
                <span className="font-mono text-xs font-semibold px-2 py-0.5 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded">
                  {chk.checklistCode}
                </span>
                <span className="text-xs font-semibold px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-full">
                  {chk.targetJobRole}
                </span>
              </div>
              <h4 className="text-base font-bold text-[var(--vtx-textPrimary)] mt-2">{chk.checklistName}</h4>
              <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
                {chk.description || 'Checklist oficial de ingreso y despacho.'}
              </p>
              <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-xs text-[var(--vtx-textMuted)]">
                <span>Obligatorio Contratación: {chk.isMandatoryForHire ? 'Sí' : 'No'}</span>
                <span>Obligatorio Despacho: {chk.isMandatoryForDispatch ? 'Sí' : 'No'}</span>
              </div>
            </div>
          ))}
        </div>

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] space-y-3">
          <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
            Requisitos Documentales Individuales y Vigencias
          </h4>
          <VortexDataTable
            columns={columns.checklistItemColumns}
            data={checklistItems}
            rowKey="id"
            emptyMessage="No hay requisitos documentales registrados."
          />
        </div>
      </div>
    );
  }

  if (activeTab === 'expedientes') {
    return (
      <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] p-6 space-y-6">
        <div className="p-5 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl">
          <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
                Simulador y Auditoría de Cumplimiento Documental de Despacho
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
                Evalúa si un viaje cumple con todos los documentos obligatorios bajo los parámetros de la empresa activa.
              </p>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton
                size="xs"
                variant="primary"
                onClick={() => ops.handleEvaluateDispatch(101, false)}
              >
                Evaluar Viaje Nacional
              </VortexButton>
              <VortexButton
                size="xs"
                variant="secondary"
                onClick={() => ops.handleEvaluateDispatch(101, true)}
              >
                Evaluar Cruce Binacional (USA)
              </VortexButton>
            </div>
          </div>

          {dispatchEvaluation && (
            <div
              className={`mt-4 p-4 rounded-lg border text-sm ${
                dispatchEvaluation.isAllowed
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2 font-bold text-base">
                {dispatchEvaluation.isAllowed ? (
                  <>
                    <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                    DESPACHO AUTORIZADO
                  </>
                ) : (
                  <>
                    <XCircle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                    DESPACHO BLOQUEADO POR FALTA DE DOCUMENTACIÓN MANDATORIA
                  </>
                )}
              </div>
              <p className="mt-1 text-xs">{dispatchEvaluation.reason}</p>
              {dispatchEvaluation.missingMandatoryDocuments.length > 0 && (
                <div className="mt-2 text-xs">
                  <span className="font-semibold">Documentos faltantes o no validados:</span>
                  <ul className="list-disc list-inside mt-1 text-[var(--vtx-semanticCritText)]">
                    {dispatchEvaluation.missingMandatoryDocuments.map((m, idx) => (
                      <li key={idx}>{m}</li>
                    ))}
                  </ul>
                </div>
              )}
            </div>
          )}
        </div>

        <div className="space-y-3">
          <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
            Documentos de Viaje en Tráfico y Dictamen de Auditoría
          </h4>
          <VortexDataTable
            columns={columns.tripDocumentColumns}
            data={tripDocuments}
            rowKey="id"
            emptyMessage="No hay documentos de viaje registrados."
          />
        </div>

        <div className="space-y-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-3">
              <span className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                Expedientes Digitales Adjuntos
              </span>
              <div className="w-48">
                <VortexSelect
                  value={filterEntityType}
                  onChange={(val) => setFilterEntityType(val)}
                  options={[
                    { value: 'UNIDAD', label: 'Unidades Tracto' },
                    { value: 'REMOLQUE', label: 'Remolques y Cajas' },
                    { value: 'CONTENEDOR', label: 'Contenedores' },
                    { value: 'GARANTIA', label: 'Pólizas de Garantía' },
                    { value: 'TRABAJADOR', label: 'Operadores' },
                  ]}
                />
              </div>
            </div>

            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => ops.setShowAttachmentModal(true)}
              icon={Plus}
            >
              Adjuntar Documento al Expediente
            </VortexButton>
          </div>

          <VortexDataTable
            columns={columns.attachmentColumns}
            data={attachments}
            rowKey="id"
            emptyMessage="No hay archivos adjuntos para esta categoría."
          />
        </div>
      </div>
    );
  }

  return null;
};
