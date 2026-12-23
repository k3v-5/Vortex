import React from 'react';
import { useVortexTheme, VortexSelect } from '../../components/vortex';
import { SupportChatSessionDetail } from '../../types/support-copilot';

interface CompanySupportConsoleQueuePanelProps {
  queue: SupportChatSessionDetail[];
  selectedSessionId: number | null;
  onSelectSession: (id: number) => void;
  statusFilter: string;
  onStatusFilterChange: (status: string) => void;
}

const statusOptions = [
  { value: 'ALL', label: 'Todos los Estatus' },
  { value: 'ESCALATED_PENDING', label: 'Escalamiento Pendiente' },
  { value: 'EXECUTIVE_ACTIVE', label: 'Ejecutivo Activo' },
  { value: 'AI_ACTIVE', label: 'IA Activa' },
  { value: 'RESOLVED', label: 'Resuelto' },
];

export const CompanySupportConsoleQueuePanel: React.FC<CompanySupportConsoleQueuePanelProps> = ({
  queue,
  selectedSessionId,
  onSelectSession,
  statusFilter,
  onStatusFilterChange,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div
      className="lg:col-span-3 rounded-[8px] border flex flex-col overflow-hidden"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      <div className="p-3 border-b flex items-center justify-between" style={{ borderColor: tokens.borderDefault }}>
        <span className="text-xs font-bold font-mono uppercase" style={{ color: tokens.textPrimary }}>
          Cola de Soporte ({queue.length})
        </span>
        <div className="w-44">
          <VortexSelect
            size="xs"
            value={statusFilter}
            onChange={onStatusFilterChange}
            options={statusOptions}
          />
        </div>
      </div>

      <div className="flex-1 overflow-y-auto divide-y" style={{ borderColor: tokens.borderDefault }}>
        {queue.length === 0 ? (
          <div className="p-6 text-center text-xs font-mono" style={{ color: tokens.textMuted }}>
            No se encontraron tickets de soporte con el filtro seleccionado.
          </div>
        ) : (
          queue.map((item) => {
            const isSelected = item.id === selectedSessionId;
            return (
              <div
                key={item.id}
                onClick={() => onSelectSession(item.id)}
                className={`p-3 cursor-pointer transition-colors text-xs font-mono ${
                  isSelected ? 'border-l-4' : ''
                }`}
                style={{
                  backgroundColor: isSelected ? tokens.bgSurface : 'transparent',
                  borderLeftColor: isSelected ? tokens.accentPrimary : 'transparent',
                }}
              >
                <div className="flex items-center justify-between gap-1 mb-1">
                  <span className="font-bold truncate" style={{ color: tokens.textPrimary }}>
                    {item.userFullName || item.username}
                  </span>
                  <span
                    className="text-[10px] px-1.5 py-0.5 rounded font-bold uppercase shrink-0"
                    style={{
                      backgroundColor:
                        item.status === 'ESCALATED_PENDING'
                          ? tokens.semanticWarnBg
                          : item.status === 'EXECUTIVE_ACTIVE'
                          ? tokens.semanticOkBg
                          : tokens.bgElevated,
                      color:
                        item.status === 'ESCALATED_PENDING'
                          ? tokens.semanticWarnText
                          : item.status === 'EXECUTIVE_ACTIVE'
                          ? tokens.semanticOkText
                          : tokens.textMuted,
                    }}
                  >
                    {item.status === 'ESCALATED_PENDING'
                      ? 'Escalado Pendiente'
                      : item.status === 'EXECUTIVE_ACTIVE'
                      ? 'Ejecutivo Activo'
                      : item.status === 'AI_ACTIVE'
                      ? 'IA Activa'
                      : item.status === 'RESOLVED'
                      ? 'Resuelto'
                      : item.status}
                  </span>
                </div>
                <div className="text-[10px] opacity-75 truncate mb-0.5" style={{ color: tokens.textMuted }}>
                  Empresa #{item.companyId} · {item.screenTitle || item.screenKey}
                </div>

                <div className="text-[11px] font-semibold truncate mb-1" style={{ color: tokens.textSecondary }}>
                  {item.subject}
                </div>

                <div className="flex items-center justify-between text-[10px]" style={{ color: tokens.textMuted }}>
                  <span>{item.screenKey}</span>
                  <span>{new Date(item.lastActivityAtUtc).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</span>
                </div>
              </div>
            );
          })
        )}
      </div>
    </div>
  );
};
