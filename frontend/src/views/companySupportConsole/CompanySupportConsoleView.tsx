import React from 'react';
import {
  VortexButton,
  VortexSelect,
  VortexBlockShell,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { getActiveCompanyId } from '../../api/client';
import { Building, RefreshCw } from 'lucide-react';
import { useCompanySupportConsole } from './useCompanySupportConsole';
import { CompanySupportConsoleKpis } from './CompanySupportConsoleKpis';
import { CompanySupportConsoleQueuePanel } from './CompanySupportConsoleQueuePanel';
import { CompanySupportConsoleChatPanel } from './CompanySupportConsoleChatPanel';
import { CompanySupportConsoleDossierPanel } from './CompanySupportConsoleDossierPanel';

export interface CompanySupportConsoleViewProps {
  companyId?: number;
}

export const CompanySupportConsoleView: React.FC<CompanySupportConsoleViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const {
    isPlatformOwner,
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    currentCompanyName,
    queue,
    selectedSessionId,
    setSelectedSessionId,
    selectedSession,
    statusFilter,
    setStatusFilter,
    isLoading,
    error,
    loadQueue,
    replyText,
    setReplyText,
    isSubmittingReply,
    handleClaim,
    handleSendReply,
    auditGrade,
    setAuditGrade,
    auditTag,
    setAuditTag,
    auditNotes,
    setAuditNotes,
    correctedAnswer,
    setCorrectedAnswer,
    auditSuccess,
    handleSubmitLlmAudit,
    pendingCount,
    activeCount,
    avgGrade,
    gradedSessions,
    avgCsat,
    csatSessions,
  } = useCompanySupportConsole(companyId);

  return (
    <VortexBlockShell
      blockId="blk-companysupportconsole"
      code="SUP-01"
      title={t('Consola de Soporte y Escalamiento Ejecutivo')}
      subtitle={t('Despacho ejecutivo humano nivel 3, expediente contextual de errores en pantalla y auditoría continua de calidad de IA.')}
      businessRulesKey="Master.CompanySupportConsole"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-2.5">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(selectedCompanyId)}
                onChange={(val) => handleCompanyChange(Number(val))}
                options={companyOptions}
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {currentCompanyName}
              </span>
            </div>
          )}

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadQueue}
            loading={isLoading}
            icon={RefreshCw}
          >
            Actualizar Cola
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <VortexErrorState
            title={t('Error en Consola de Soporte')}
            message={error}
            onRetry={loadQueue}
          />
        )}

        <CompanySupportConsoleKpis
          pendingCount={pendingCount}
          activeCount={activeCount}
          avgGrade={avgGrade}
          gradedSessionsCount={gradedSessions.length}
          avgCsat={avgCsat}
          csatSessionsCount={csatSessions.length}
        />

        <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 min-h-[680px]">
          <CompanySupportConsoleQueuePanel
            queue={queue}
            selectedSessionId={selectedSessionId}
            onSelectSession={setSelectedSessionId}
            statusFilter={statusFilter}
            onStatusFilterChange={setStatusFilter}
          />

          <CompanySupportConsoleChatPanel
            selectedSession={selectedSession}
            onClaim={handleClaim}
            replyText={replyText}
            onReplyTextChange={setReplyText}
            onSendReply={handleSendReply}
            isSubmittingReply={isSubmittingReply}
          />

          <CompanySupportConsoleDossierPanel
            selectedSession={selectedSession}
            auditGrade={auditGrade}
            onAuditGradeChange={setAuditGrade}
            auditTag={auditTag}
            onAuditTagChange={setAuditTag}
            auditNotes={auditNotes}
            onAuditNotesChange={setAuditNotes}
            correctedAnswer={correctedAnswer}
            onCorrectedAnswerChange={setCorrectedAnswer}
            auditSuccess={auditSuccess}
            onSubmitAudit={handleSubmitLlmAudit}
          />
        </div>
      </div>
    </VortexBlockShell>
  );
};
