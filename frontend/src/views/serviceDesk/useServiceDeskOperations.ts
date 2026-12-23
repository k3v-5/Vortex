import { useState } from 'react';
import { api } from '../../api/client';
import {
  ServiceDeskTicketDto,
  CreateTicketRequest,
  AssignTicketRequest,
  ResolveTicketRequest,
  CloseTicketRequest,
  CreateTaskRequest,
  CreateKnowledgeArticleRequest,
} from '../../types/modular-engine';

interface UseServiceDeskOperationsProps {
  companyId: number;
  userName?: string;
  userEmail?: string;
  onRefresh: () => void;
  setFeedback: (fb: { type: 'ok' | 'err'; text: string } | null) => void;
}

export function useServiceDeskOperations({
  companyId,
  userName,
  userEmail,
  onRefresh,
  setFeedback,
}: UseServiceDeskOperationsProps) {
  const [showCreateTicketModal, setShowCreateTicketModal] = useState<boolean>(false);
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [showCloseModal, setShowCloseModal] = useState<boolean>(false);
  const [showCreateTaskModal, setShowCreateTaskModal] = useState<boolean>(false);
  const [showCreateArticleModal, setShowCreateArticleModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [selectedTicket, setSelectedTicket] = useState<ServiceDeskTicketDto | null>(null);

  const [newTicketForm, setNewTicketForm] = useState<CreateTicketRequest>({
    companyId,
    title: '',
    description: '',
    ticketType: 'Incidente',
    priority: 'Media',
    requesterUserName: userName || '',
    requesterEmail: userEmail || '',
    requesterDepartment: '',
    requesterWorkstationOrDevice: '',
    systemModuleCategory: 'Trafico',
    isCriticalSystemHalt: false,
    estimatedLaborHours: 0,
  });

  const [assignForm, setAssignForm] = useState<AssignTicketRequest>({
    assignedEngineerUserName: '',
    assignedByUserName: '',
    estimatedLaborHours: 0,
  });

  const [resolveForm, setResolveForm] = useState<ResolveTicketRequest>({
    resolvedByUserName: '',
    resolutionNotes: '',
    rootCauseAnalysis: '',
    actualLaborHours: 0,
  });

  const [closeForm, setCloseForm] = useState<CloseTicketRequest>({
    closedByUserName: '',
    closingTokenHmac: '',
    userRatingScore: 0,
    userFeedbackComments: '',
  });

  const [newTaskForm, setNewTaskForm] = useState<CreateTaskRequest>({
    ticketId: 0,
    title: '',
    description: '',
    kanbanColumn: 'Backlog',
    priority: 'Media',
    assignedToUserName: '',
    estimatedHours: 0,
  });

  const [newArticleForm, setNewArticleForm] = useState<CreateKnowledgeArticleRequest>({
    companyId,
    title: '',
    systemModuleCategory: 'General',
    contentMarkdown: '',
    searchKeywords: '',
  });

  const handleCreateTicket = async () => {
    if (!newTicketForm.title.trim() || !newTicketForm.description.trim()) {
      setFeedback({ type: 'err', text: 'El título y la descripción del ticket son obligatorios.' });
      return;
    }
    try {
      await api.serviceDesk.createTicket({ ...newTicketForm, companyId });
      setFeedback({ type: 'ok', text: 'Ticket registrado con éxito en Mesa de Ayuda.' });
      setShowCreateTicketModal(false);
      setNewTicketForm({
        companyId,
        title: '',
        description: '',
        ticketType: 'Incidente',
        priority: 'Media',
        requesterUserName: userName || '',
        requesterEmail: userEmail || '',
        requesterDepartment: '',
        requesterWorkstationOrDevice: '',
        systemModuleCategory: 'Trafico',
        isCriticalSystemHalt: false,
        estimatedLaborHours: 0,
      });
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al crear el ticket.' });
    }
  };

  const handleAssignTicket = async () => {
    if (!selectedTicket) return;
    try {
      await api.serviceDesk.assignTicket(selectedTicket.id, assignForm);
      setFeedback({ type: 'ok', text: `Ticket ${selectedTicket.ticketFolio} asignado a ${assignForm.assignedEngineerUserName}.` });
      setShowAssignModal(false);
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al asignar el ticket.' });
    }
  };

  const handleResolveTicket = async () => {
    if (!selectedTicket) return;
    if (!resolveForm.resolutionNotes.trim() || resolveForm.resolutionNotes.length < 10) {
      setFeedback({ type: 'err', text: 'Las notas de resolución técnica deben contener al menos 10 caracteres.' });
      return;
    }
    try {
      await api.serviceDesk.resolveTicket(selectedTicket.id, resolveForm);
      setFeedback({ type: 'ok', text: `Ticket ${selectedTicket.ticketFolio} marcado como RESUELTO.` });
      setShowResolveModal(false);
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al resolver el ticket.' });
    }
  };

  const handleCloseTicket = async () => {
    if (!selectedTicket) return;
    try {
      await api.serviceDesk.closeTicket(selectedTicket.id, closeForm);
      setFeedback({ type: 'ok', text: `Ticket ${selectedTicket.ticketFolio} CERRADO formalmente con sello digital.` });
      setShowCloseModal(false);
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al cerrar el ticket.' });
    }
  };

  const handleMoveKanban = async (taskId: number, newCol: string) => {
    try {
      await api.serviceDesk.updateTaskKanban(taskId, { newKanbanColumn: newCol, actualHoursSpent: 0.5 });
      setFeedback({ type: 'ok', text: `Tarea reubicada a columna ${newCol}.` });
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al mover columna Kanban.' });
    }
  };

  const handleCreateTask = async () => {
    if (!newTaskForm.title.trim()) {
      setFeedback({ type: 'err', text: 'El título de la tarea es obligatorio.' });
      return;
    }
    try {
      await api.serviceDesk.createTask(newTaskForm);
      setFeedback({ type: 'ok', text: 'Tarea agregada al WorkBoard Kanban.' });
      setShowCreateTaskModal(false);
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al crear la tarea.' });
    }
  };

  const handleVoteArticle = async (articleId: number) => {
    try {
      await api.serviceDesk.voteArticleHelpful(articleId);
      setFeedback({ type: 'ok', text: '¡Gracias por calificar la utilidad del artículo!' });
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al registrar voto.' });
    }
  };

  const handleCreateArticle = async () => {
    if (!newArticleForm.title.trim() || !newArticleForm.contentMarkdown.trim()) {
      setFeedback({ type: 'err', text: 'Título y contenido del artículo son obligatorios.' });
      return;
    }
    try {
      await api.serviceDesk.createKnowledgeArticle({ ...newArticleForm, companyId });
      setFeedback({ type: 'ok', text: 'Artículo publicado en la Base de Conocimiento.' });
      setShowCreateArticleModal(false);
      setNewArticleForm({
        companyId,
        title: '',
        systemModuleCategory: 'General',
        contentMarkdown: '',
        searchKeywords: '',
      });
      onRefresh();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al publicar artículo.' });
    }
  };

  return {
    showCreateTicketModal,
    setShowCreateTicketModal,
    showAssignModal,
    setShowAssignModal,
    showResolveModal,
    setShowResolveModal,
    showCloseModal,
    setShowCloseModal,
    showCreateTaskModal,
    setShowCreateTaskModal,
    showCreateArticleModal,
    setShowCreateArticleModal,
    showDetailModal,
    setShowDetailModal,
    selectedTicket,
    setSelectedTicket,
    newTicketForm,
    setNewTicketForm,
    assignForm,
    setAssignForm,
    resolveForm,
    setResolveForm,
    closeForm,
    setCloseForm,
    newTaskForm,
    setNewTaskForm,
    newArticleForm,
    setNewArticleForm,
    handleCreateTicket,
    handleAssignTicket,
    handleResolveTicket,
    handleCloseTicket,
    handleMoveKanban,
    handleCreateTask,
    handleVoteArticle,
    handleCreateArticle,
  };
}
