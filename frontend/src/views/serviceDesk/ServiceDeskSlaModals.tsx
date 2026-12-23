import React from 'react';
import {
  ServiceDeskTicketDto,
  CloseTicketRequest,
  CreateTaskRequest,
  CreateKnowledgeArticleRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexValidatedInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TICKET_MODULE_OPTIONS } from './types';

interface CloseTicketModalProps {
  isOpen: boolean;
  onClose: () => void;
  ticket: ServiceDeskTicketDto | null;
  form: CloseTicketRequest;
  setForm: React.Dispatch<React.SetStateAction<CloseTicketRequest>>;
  onSubmit: () => void;
}

export const CloseTicketModal: React.FC<CloseTicketModalProps> = ({
  isOpen,
  onClose,
  ticket,
  form,
  setForm,
  onSubmit,
}) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title={`Cierre Administrativo de Ticket ${ticket?.ticketFolio}`}
    subtitle="Confirmación de conformidad por parte del usuario y sellado digital criptográfico."
  >
    <div className="space-y-4">
      <div>
        <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Calificación del Servicio (1 a 5 estrellas)</label>
        <VortexSelect
          size="sm"
          value={form.userRatingScore}
          onChange={(val) => setForm((f) => ({ ...f, userRatingScore: Number(val) }))}
          ariaLabel="Calificación de servicio"
          className="w-full"
          options={[
            { value: '5', label: '⭐⭐⭐⭐⭐ 5 - Excelente' },
            { value: '4', label: '⭐⭐⭐⭐ 4 - Bueno' },
            { value: '3', label: '⭐⭐⭐ 3 - Regular' },
            { value: '2', label: '⭐⭐ 2 - Deficiente' },
            { value: '1', label: '⭐ 1 - Pésimo' },
          ]}
        />
      </div>

      <VortexValidatedInput
        label="Comentarios del Usuario"
        value={form.userFeedbackComments ?? ''}
        onChange={(val) => setForm((f) => ({ ...f, userFeedbackComments: val }))}
      />

      <div>
        <VortexValidatedInput
          label="Token Criptográfico de Autorización (Opcional / Auditoría)"
          value={form.closingTokenHmac ?? ''}
          onChange={(val) => setForm((f) => ({ ...f, closingTokenHmac: val }))}
          placeholder="Firma de autorización digital"
        />
        <span className="text-[10px] text-[color:var(--vtx-semanticWarnText)] mt-1 block">
          * Obligatorio si la política de la empresa exige sellado criptográfico para tickets de prioridad Crítica o Alta.
        </span>
      </div>

      <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
        <VortexButton variant="ghost" size="sm" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" size="sm" onClick={onSubmit}>
          Cerrar y Sellar
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface CreateTaskModalProps {
  isOpen: boolean;
  onClose: () => void;
  tickets: ServiceDeskTicketDto[];
  form: CreateTaskRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateTaskRequest>>;
  onSubmit: () => void;
}

export const CreateTaskModal: React.FC<CreateTaskModalProps> = ({
  isOpen,
  onClose,
  tickets,
  form,
  setForm,
  onSubmit,
}) => {
  const { t: vt } = useVortexI18n();
  const ticketOptions = [
    { value: '0', label: 'Seleccione Ticket...' },
    ...tickets.map((t) => ({
      value: String(t.id),
      label: `${t.ticketFolio} - ${t.title.slice(0, 30)}...`,
    })),
  ];

  const kanbanColOptions = [
    { value: 'Backlog', label: 'Backlog' },
    { value: 'ToDo', label: 'Por Hacer' },
    { value: 'InProgress', label: 'En Proceso' },
    { value: 'Testing', label: 'Pruebas / QA' },
  ];

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={vt('Crear Nueva Tarea en WorkBoard TI')}
      subtitle={vt('Asignación técnica en tablero Kanban de soporte o desarrollo.')}
    >
      <div className="space-y-4">
        <VortexValidatedInput
          label="Título de la Tarea"
          value={form.title}
          onChange={(val) => setForm((f) => ({ ...f, title: val }))}
          placeholder={vt('Ej. Depuración de traza en endpoint de facturación')}
        />

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Ticket Asociado</label>
            <VortexSelect
              size="sm"
              value={String(form.ticketId)}
              onChange={(val) => setForm((f) => ({ ...f, ticketId: Number(val) }))}
              ariaLabel="Ticket asociado"
              className="w-full"
              options={ticketOptions}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Columna Inicial</label>
            <VortexSelect
              size="sm"
              value={form.kanbanColumn}
              onChange={(val) => setForm((f) => ({ ...f, kanbanColumn: val }))}
              ariaLabel="Columna inicial"
              className="w-full"
              options={kanbanColOptions}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Responsable"
            value={form.assignedToUserName}
            onChange={(val) => setForm((f) => ({ ...f, assignedToUserName: val }))}
          />
          <VortexValidatedInput
            label="Horas Estimadas"
            value={String(form.estimatedHours)}
            onChange={(val) => setForm((f) => ({ ...f, estimatedHours: Number(val) || 1.0 }))}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            
            {vt('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" onClick={onSubmit}>
            Guardar Tarea
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface CreateArticleModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateKnowledgeArticleRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateKnowledgeArticleRequest>>;
  onSubmit: () => void;
}

export const CreateArticleModal: React.FC<CreateArticleModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Publicar Artículo en Base de Conocimiento (KB)"
    subtitle="Documentación técnica y guías de autoayuda para los colaboradores."
  >
    <div className="space-y-4">
      <VortexValidatedInput
        label="Título del Artículo"
        value={form.title}
        onChange={(val) => setForm((f) => ({ ...f, title: val }))}
        placeholder="Ej. Cómo configurar lector de código de barras Honeywell en almacén"
      />

      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Módulo del Sistema</label>
          <VortexSelect
            size="sm"
            value={form.systemModuleCategory}
            onChange={(val) => setForm((f) => ({ ...f, systemModuleCategory: val }))}
            ariaLabel="Módulo del artículo"
            className="w-full"
            options={TICKET_MODULE_OPTIONS}
          />
        </div>

        <VortexValidatedInput
          label="Palabras Clave (Tags)"
          value={form.searchKeywords}
          onChange={(val) => setForm((f) => ({ ...f, searchKeywords: val }))}
          placeholder="zebra, scanner, com1, baudrate"
        />
      </div>

      <div>
        <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Contenido Markdown</label>
        <VortexTextarea
          rows={6}
          value={form.contentMarkdown}
          onChange={(val) => setForm((f) => ({ ...f, contentMarkdown: val }))}
          placeholder="# Pasos para configuración&#10;1. Conectar cable USB...&#10;2. Escanear código de emparejamiento..."
          className="w-full font-mono"
        />
      </div>

      <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
        <VortexButton variant="ghost" size="sm" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" size="sm" onClick={onSubmit}>
          Publicar Artículo
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);
