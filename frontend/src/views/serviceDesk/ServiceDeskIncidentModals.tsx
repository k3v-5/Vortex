import React from 'react';
import {
  ServiceDeskTicketDto,
  CreateTicketRequest,
  AssignTicketRequest,
  ResolveTicketRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexValidatedInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  TICKET_TYPE_OPTIONS,
  TICKET_PRIORITY_OPTIONS,
  TICKET_MODULE_OPTIONS,
} from './types';

interface CreateTicketModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateTicketRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateTicketRequest>>;
  onSubmit: () => void;
}

export const CreateTicketModal: React.FC<CreateTicketModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Levantar Nuevo Ticket de Soporte TI"
    subtitle="Mesa de ayuda y registro de incidentes o peticiones de servicio."
  >
    <div className="space-y-4">
      <VortexValidatedInput
        label="Título / Resumen del Incidente"
        value={form.title}
        onChange={(val) => setForm((f) => ({ ...f, title: val }))}
        placeholder="Ej. Error al timbrar factura CFDI 4.0 con Carta Porte"
      />

      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Tipo de Ticket</label>
          <VortexSelect
            size="sm"
            value={form.ticketType}
            onChange={(val) => setForm((f) => ({ ...f, ticketType: val }))}
            ariaLabel="Tipo de ticket"
            className="w-full"
            options={TICKET_TYPE_OPTIONS}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Prioridad</label>
          <VortexSelect
            size="sm"
            value={form.priority}
            onChange={(val) => setForm((f) => ({ ...f, priority: val }))}
            ariaLabel="Prioridad del ticket"
            className="w-full"
            options={TICKET_PRIORITY_OPTIONS}
          />
        </div>
      </div>

      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Módulo del Sistema</label>
          <VortexSelect
            size="sm"
            value={form.systemModuleCategory}
            onChange={(val) => setForm((f) => ({ ...f, systemModuleCategory: val }))}
            ariaLabel="Módulo del sistema"
            className="w-full"
            options={TICKET_MODULE_OPTIONS}
          />
        </div>

        <VortexValidatedInput
          label="Departamento Solicitante"
          value={form.requesterDepartment}
          onChange={(val) => setForm((f) => ({ ...f, requesterDepartment: val }))}
        />
      </div>

      <div className="grid grid-cols-2 gap-3">
        <VortexValidatedInput
          label="Usuario Solicitante"
          value={form.requesterUserName}
          onChange={(val) => setForm((f) => ({ ...f, requesterUserName: val }))}
        />
        <VortexValidatedInput
          label="Dispositivo / Estación"
          value={form.requesterWorkstationOrDevice}
          onChange={(val) => setForm((f) => ({ ...f, requesterWorkstationOrDevice: val }))}
        />
      </div>

      <div>
        <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Descripción Detallada del Problema</label>
        <VortexTextarea
          rows={4}
          value={form.description}
          onChange={(val) => setForm((f) => ({ ...f, description: val }))}
          placeholder="Describa el comportamiento inesperado, pasos para reproducir o mensaje de error exacto..."
          className="w-full"
        />
      </div>

      <div className="p-3 bg-[color:var(--vtx-semanticCritBg)] border border-[color:var(--vtx-semanticCritBorder)] rounded-lg">
        <VortexCheckbox
          checked={form.isCriticalSystemHalt}
          onChange={(checked) => setForm((f) => ({ ...f, isCriticalSystemHalt: checked }))}
          label="¿Es un paro crítico total de operación? (Aplica SLA prioritario inmediato)"
        />
      </div>

      <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
        <VortexButton variant="ghost" size="sm" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" size="sm" onClick={onSubmit}>
          Crear Ticket
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface AssignTicketModalProps {
  isOpen: boolean;
  onClose: () => void;
  ticket: ServiceDeskTicketDto | null;
  form: AssignTicketRequest;
  setForm: React.Dispatch<React.SetStateAction<AssignTicketRequest>>;
  onSubmit: () => void;
}

export const AssignTicketModal: React.FC<AssignTicketModalProps> = ({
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
    title={`Asignar Ingeniero a Ticket ${ticket?.ticketFolio}`}
    subtitle="Designación de especialista técnico responsable de resolver la incidencia."
  >
    <div className="space-y-4">
      <VortexValidatedInput
        label="Ingeniero Asignado"
        value={form.assignedEngineerUserName}
        onChange={(val) => setForm((f) => ({ ...f, assignedEngineerUserName: val }))}
      />
      <VortexValidatedInput
        label="Horas Estimadas de Trabajo"
        value={String(form.estimatedLaborHours ?? 2.0)}
        onChange={(val) => setForm((f) => ({ ...f, estimatedLaborHours: Number(val) || 2.0 }))}
      />

      <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
        <VortexButton variant="ghost" size="sm" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" size="sm" onClick={onSubmit}>
          Confirmar Asignación
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface ResolveTicketModalProps {
  isOpen: boolean;
  onClose: () => void;
  ticket: ServiceDeskTicketDto | null;
  form: ResolveTicketRequest;
  setForm: React.Dispatch<React.SetStateAction<ResolveTicketRequest>>;
  onSubmit: () => void;
}

export const ResolveTicketModal: React.FC<ResolveTicketModalProps> = ({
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
    title={`Resolver Incidencia ${ticket?.ticketFolio}`}
    subtitle="Registro de notas técnicas de solución y análisis causa raíz."
  >
    <div className="space-y-4">
      <div>
        <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Notas Técnicas de Solución</label>
        <VortexTextarea
          rows={3}
          value={form.resolutionNotes}
          onChange={(val) => setForm((f) => ({ ...f, resolutionNotes: val }))}
          placeholder="Explique las acciones tomadas para resolver la incidencia (código corregido, script SQL, reinicio)..."
          className="w-full"
        />
      </div>

      <div>
        <label className="block text-xs font-semibold mb-1 text-[color:var(--vtx-textPrimary)]">Análisis Causa Raíz (RCA)</label>
        <VortexTextarea
          rows={2}
          value={form.rootCauseAnalysis ?? ''}
          onChange={(val) => setForm((f) => ({ ...f, rootCauseAnalysis: val }))}
          placeholder="¿Qué provocó originalmente la incidencia? (Bug de versión, fallo de enlace, omisión de datos)..."
          className="w-full"
        />
      </div>

      <VortexValidatedInput
        label="Horas Reales Invertidas"
        value={String(form.actualLaborHours)}
        onChange={(val) => setForm((f) => ({ ...f, actualLaborHours: Number(val) || 1.0 }))}
      />

      <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
        <VortexButton variant="ghost" size="sm" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" size="sm" onClick={onSubmit}>
          Guardar Resolución
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface TicketDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  ticket: ServiceDeskTicketDto | null;
}

export const TicketDetailModal: React.FC<TicketDetailModalProps> = ({
  isOpen,
  onClose,
  ticket,
}) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title={`Expediente Técnico - ${ticket?.ticketFolio}`}
    subtitle={ticket?.title}
  >
    {ticket && (
      <div className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3 p-3 bg-[color:var(--vtx-bgElevated)] rounded-lg">
          <div>
            <span className="text-[color:var(--vtx-textMuted)] block">Solicitante:</span>
            <span className="font-semibold text-[var(--vtx-textPrimary)]">{ticket.requesterUserName}</span> ({ticket.requesterDepartment})
          </div>
          <div>
            <span className="text-[color:var(--vtx-textMuted)] block">Dispositivo:</span>
            <span className="font-semibold text-[var(--vtx-textPrimary)]">{ticket.requesterWorkstationOrDevice || 'N/A'}</span>
          </div>
          <div>
            <span className="text-[color:var(--vtx-textMuted)] block">Prioridad / Estatus:</span>
            <div className="flex items-center gap-1.5 mt-0.5">
              <VortexStatusBadge status={ticket.priority === 'CriticaSLA' ? 'DANGER' : 'DEFAULT'} labelOverride={ticket.priority} />
              <VortexStatusBadge status={ticket.status === 'Cerrado' ? 'SUCCESS' : 'INFO'} labelOverride={ticket.status} />
            </div>
          </div>
          <div>
            <span className="text-[color:var(--vtx-textMuted)] block">Ingeniero:</span>
            <span className="font-semibold text-[var(--vtx-textPrimary)]">{ticket.assignedEngineerUserName || 'Sin Asignar'}</span>
          </div>
        </div>

        <div>
          <span className="text-[color:var(--vtx-textMuted)] block font-semibold mb-1">Descripción:</span>
          <p className="p-3 bg-[color:var(--vtx-bgElevated)] rounded-lg border border-[color:var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)]">
            {ticket.description}
          </p>
        </div>

        {ticket.resolutionNotes && (
          <div>
            <span className="text-[color:var(--vtx-semanticOkText)] block font-semibold mb-1">Notas de Solución:</span>
            <p className="p-3 bg-[color:var(--vtx-semanticOkBg)] rounded-lg border border-[color:var(--vtx-semanticOkBorder)] text-[color:var(--vtx-semanticOkText)]">
              {ticket.resolutionNotes}
            </p>
          </div>
        )}

        {ticket.rootCauseAnalysis && (
          <div>
            <span className="text-[color:var(--vtx-semanticWarnText)] block font-semibold mb-1">Análisis Causa Raíz (RCA):</span>
            <p className="p-3 bg-[color:var(--vtx-semanticWarnBg)] rounded-lg border border-[color:var(--vtx-semanticWarnBorder)] text-[color:var(--vtx-semanticWarnText)]">
              {ticket.rootCauseAnalysis}
            </p>
          </div>
        )}

        {ticket.digitalClosingSealSha256 && (
          <div className="p-3 bg-[color:var(--vtx-bgElevated)] rounded-lg border border-[color:var(--vtx-borderDefault)] space-y-1">
            <span className="text-[10px] text-[color:var(--vtx-textMuted)] font-mono block">Folio de Control de Cierre:</span>
            <div className="font-mono text-[11px] text-[color:var(--vtx-semanticCryoText)] break-all">
              {ticket.digitalClosingSealSha256}
            </div>
          </div>
        )}

        <div className="flex justify-end pt-3 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            Cerrar Expediente
          </VortexButton>
        </div>
      </div>
    )}
  </VortexModal>
);
