import { VortexStatusBadge } from '../../components/vortex';
import {
  SystemEmailNotificationMessageDto,
  CompanyShareholderRecordDto,
} from '../../types/modular-engine';
import { FileText } from 'lucide-react';

export function getEmailColumns() {
  return [
    {
      id: 'messageTrackingId',
      header: 'Folio Rastreo',
      render: (email: SystemEmailNotificationMessageDto) => (
        <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
          {email.messageTrackingId}
        </span>
      ),
    },
    {
      id: 'senderEmail',
      header: 'Remitente',
      key: 'senderEmail',
      render: (email: SystemEmailNotificationMessageDto) => (
        <span>{email.senderEmail}</span>
      ),
    },
    {
      id: 'recipientEmails',
      header: 'Destinatarios',
      render: (email: SystemEmailNotificationMessageDto) => (
        <span className="max-w-xs truncate block">{email.recipientEmails}</span>
      ),
    },
    {
      id: 'subject',
      header: 'Asunto',
      render: (email: SystemEmailNotificationMessageDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{email.subject}</span>
      ),
    },
    {
      id: 'attachments',
      header: 'Adjuntos',
      align: 'center' as const,
      render: (email: SystemEmailNotificationMessageDto) =>
        email.hasAttachments ? (
          <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticCryoText)] font-semibold">
            <FileText className="h-4 w-4" />
            {email.attachmentFileNames.split(';').length}
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">-</span>
        ),
    },
    {
      id: 'deliveryStatus',
      header: 'Estatus',
      align: 'center' as const,
      render: (email: SystemEmailNotificationMessageDto) => (
        <VortexStatusBadge
          status={email.deliveryStatus === 'ENVIADO' ? 'completed' : 'pending'}
          labelOverride={email.deliveryStatus}
        />
      ),
    },
    {
      id: 'sentAtUtc',
      header: 'Fecha Envío',
      align: 'center' as const,
      render: (email: SystemEmailNotificationMessageDto) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          {email.sentAtUtc ? new Date(email.sentAtUtc).toLocaleString('es-MX') : '-'}
        </span>
      ),
    },
  ];
}

export function getShareholderColumns() {
  return [
    {
      id: 'shareholderName',
      header: 'Razón Social / Accionista',
      render: (sh: CompanyShareholderRecordDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          {sh.shareholderName}
        </span>
      ),
    },
    {
      id: 'taxIdRfc',
      header: 'RFC',
      render: (sh: CompanyShareholderRecordDto) => (
        <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
          {sh.taxIdRfc}
        </span>
      ),
    },
    {
      id: 'nationality',
      header: 'Nacionalidad',
      key: 'nationality',
      render: (sh: CompanyShareholderRecordDto) => (
        <span>{sh.nationality}</span>
      ),
    },
    {
      id: 'participationPercentage',
      header: '% Participación',
      align: 'right' as const,
      render: (sh: CompanyShareholderRecordDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          {sh.participationPercentage.toFixed(2)}%
        </span>
      ),
    },
    {
      id: 'sharesCount',
      header: 'No. Acciones',
      align: 'right' as const,
      render: (sh: CompanyShareholderRecordDto) => (
        <span>{sh.sharesCount.toLocaleString()}</span>
      ),
    },
    {
      id: 'capitalContribution',
      header: 'Capital Aportado',
      align: 'right' as const,
      render: (sh: CompanyShareholderRecordDto) => (
        <span className="font-mono font-medium">
          ${sh.capitalContribution.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'isLegalRepresentative',
      header: 'Rep. Legal',
      align: 'center' as const,
      render: (sh: CompanyShareholderRecordDto) =>
        sh.isLegalRepresentative ? (
          <span className="inline-flex rounded-full bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
            Apoderado
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">-</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center' as const,
      render: (sh: CompanyShareholderRecordDto) => (
        <VortexStatusBadge status="completed" labelOverride={sh.status} />
      ),
    },
  ];
}
