import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  SupportChatSessionDetail,
  SubmitCompanyLlmAuditRequest,
} from '../../types/support-copilot';

export function useCompanySupportConsole(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  // Para SuperAdmin/Plataforma inicia en 0 (Todas las Empresas) para ver cualquier escalamiento sin importar la empresa origen
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    isPlatformOwner ? 0 : (initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1)
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setSelectedSessionId(null);
  };

  useEffect(() => {
    if (!isPlatformOwner && initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId, isPlatformOwner, selectedCompanyId]);

  const [queue, setQueue] = useState<SupportChatSessionDetail[]>([]);
  const [selectedSessionId, setSelectedSessionId] = useState<number | null>(null);
  const [selectedSession, setSelectedSession] = useState<SupportChatSessionDetail | null>(null);
  const [statusFilter, setStatusFilter] = useState<string>('ALL');
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [replyText, setReplyText] = useState('');
  const [isSubmittingReply, setIsSubmittingReply] = useState(false);

  // LLM Audit Form State
  const [auditGrade, setAuditGrade] = useState<number>(4);
  const [auditTag, setAuditTag] = useState<string>('ACCURATE');
  const [auditNotes, setAuditNotes] = useState<string>('');
  const [correctedAnswer, setCorrectedAnswer] = useState<string>('');
  const [auditSuccess, setAuditSuccess] = useState(false);

  const loadQueue = useCallback(async () => {
    try {
      setIsLoading(true);
      setError(null);
      const data = await api.supportCopilot.getCompanyQueue(
        statusFilter,
        isPlatformOwner ? selectedCompanyId : undefined
      );
      setQueue(data);
      setSelectedSessionId((currentId) => {
        if (currentId && data.some((d) => d.id === currentId)) return currentId;
        const prioritized = data.find((d) => d.status === 'ESCALATED_PENDING') ?? data[0];
        return prioritized ? prioritized.id : null;
      });
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar la cola de soporte.');
    } finally {
      setIsLoading(false);
    }
  }, [statusFilter, selectedCompanyId, isPlatformOwner]);

  useEffect(() => {
    loadQueue();
    const intervalId = window.setInterval(loadQueue, 10000);
    return () => window.clearInterval(intervalId);
  }, [loadQueue]);

  useEffect(() => {
    if (!selectedSessionId) {
      setSelectedSession(null);
      return;
    }
    const found = queue.find((item) => item.id === selectedSessionId) || null;
    setSelectedSession(found);
    if (found?.companyLlmQualityRating) {
      setAuditGrade(found.companyLlmQualityRating);
    }
    if (found?.companyLlmEvaluationTag) {
      setAuditTag(found.companyLlmEvaluationTag);
    }
    if (found?.companyLlmAuditNotes !== undefined) {
      setAuditNotes(found.companyLlmAuditNotes || '');
    }
  }, [selectedSessionId, queue]);

  const handleClaim = async () => {
    if (!selectedSessionId) return;
    try {
      setError(null);
      const targetCompanyId = selectedSession?.companyId || (selectedCompanyId > 0 ? selectedCompanyId : undefined);
      const updated = await api.supportCopilot.claimCompanySession(selectedSessionId, targetCompanyId);
      setSelectedSession(updated);
      setQueue((prev) => prev.map((item) => (item.id === updated.id ? updated : item)));
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al tomar la sesión de soporte.');
    }
  };

  const handleSendReply = async (markResolved: boolean = false) => {
    if (!selectedSessionId || !replyText.trim()) return;
    setIsSubmittingReply(true);
    try {
      setError(null);
      const targetCompanyId = selectedSession?.companyId || (selectedCompanyId > 0 ? selectedCompanyId : undefined);
      await api.supportCopilot.sendExecutiveReply(
        selectedSessionId,
        {
          sessionId: selectedSessionId,
          messageText: replyText.trim(),
          markAsResolved: markResolved,
        },
        targetCompanyId
      );
      setReplyText('');
      await loadQueue();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al enviar respuesta ejecutiva.');
    } finally {
      setIsSubmittingReply(false);
    }
  };

  const handleSubmitLlmAudit = async () => {
    if (!selectedSessionId) return;
    try {
      setError(null);
      const targetCompanyId = selectedSession?.companyId || (selectedCompanyId > 0 ? selectedCompanyId : undefined);
      const lastAiMessage = selectedSession?.messages.filter((m) => m.senderType === 'AI_COPILOT').pop();
      const payload: SubmitCompanyLlmAuditRequest = {
        sessionId: selectedSessionId,
        messageId: lastAiMessage?.id,
        llmQualityRating: auditGrade,
        evaluationTag: auditTag,
        auditNotes,
        correctedOfficialAnswer: correctedAnswer.trim() || undefined,
      };
      await api.supportCopilot.submitCompanyLlmAudit(payload, targetCompanyId);
      setAuditSuccess(true);
      setTimeout(() => setAuditSuccess(false), 3000);
      await loadQueue();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar la auditoría de IA.');
    }
  };

  // KPI Calculations
  const pendingCount = useMemo(() => queue.filter((s) => s.status === 'ESCALATED_PENDING').length, [queue]);
  const activeCount = useMemo(() => queue.filter((s) => s.status === 'EXECUTIVE_ACTIVE').length, [queue]);
  const gradedSessions = useMemo(() => queue.filter((s) => s.companyLlmQualityRating), [queue]);
  const avgGrade = useMemo(() => {
    return gradedSessions.length > 0
      ? (gradedSessions.reduce((acc, s) => acc + (s.companyLlmQualityRating || 0), 0) / gradedSessions.length).toFixed(1)
      : 'N/A';
  }, [gradedSessions]);
  const csatSessions = useMemo(() => queue.filter((s) => s.userCsatRating), [queue]);
  const avgCsat = useMemo(() => {
    return csatSessions.length > 0
      ? (csatSessions.reduce((acc, s) => acc + (s.userCsatRating || 0), 0) / csatSessions.length).toFixed(1)
      : 'N/A';
  }, [csatSessions]);

  const companyOptions = useMemo(() => {
    const base = (availableCompanies && availableCompanies.length > 0)
      ? availableCompanies.map((c) => ({
          value: String(c.id),
          label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
        }))
      : [{ value: String(selectedCompanyId || 1), label: `Empresa ${selectedCompanyId || 1}` }];

    if (isPlatformOwner) {
      return [{ value: '0', label: 'Todas las Empresas (Vista Global)' }, ...base];
    }
    return base;
  }, [availableCompanies, selectedCompanyId, isPlatformOwner]);

  const currentCompanyName = useMemo(() => {
    const found = companyOptions.find((c) => c.value === String(selectedCompanyId));
    return found?.label || `Empresa ${selectedCompanyId}`;
  }, [companyOptions, selectedCompanyId]);

  return {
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
    setError,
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
    gradedSessions,
    avgGrade,
    csatSessions,
    avgCsat,
  };
}
