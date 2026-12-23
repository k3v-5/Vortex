import React from 'react';
import {
  FileText,
  CheckCircle,
  AlertTriangle,
  XCircle,
  ClipboardCheck,
  Activity,
} from 'lucide-react';
import { useVortexTheme } from '../../components/vortex';
import { PhysicalInspectionDashboardSummaryDto } from '../../types/modular-engine';

interface PhysicalInspectionSummaryCardsProps {
  kpis: PhysicalInspectionDashboardSummaryDto | null;
}

export const PhysicalInspectionSummaryCards: React.FC<PhysicalInspectionSummaryCardsProps> = ({ kpis }) => {
  const { tokens } = useVortexTheme();

  const cards = [
    {
      title: 'Total Dictámenes',
      value: kpis?.totalInspectionsCount ?? 0,
      subtitle: 'Inspecciones oficiales',
      icon: FileText,
      iconColor: 'text-[var(--vtx-semanticCryoText)]',
      valueColor: tokens.textPrimary,
    },
    {
      title: 'Aprobados 100%',
      value: kpis?.passedCount ?? 0,
      subtitle: 'Conformidad plena',
      icon: CheckCircle,
      iconColor: 'text-[var(--vtx-semanticOkText)]',
      valueColor: tokens.semanticOkText,
    },
    {
      title: 'Con Observaciones',
      value: kpis?.passedWithObservationsCount ?? 0,
      subtitle: 'Defectos menores (Tipo B)',
      icon: AlertTriangle,
      iconColor: 'text-[var(--vtx-semanticWarnText)]',
      valueColor: tokens.semanticWarnText,
    },
    {
      title: 'Fuera de Servicio',
      value: kpis?.outOfServiceCount ?? 0,
      subtitle: 'Inmovilizados (Defectos A)',
      icon: XCircle,
      iconColor: 'text-[var(--vtx-semanticCritText)]',
      valueColor: tokens.semanticCritText,
    },
    {
      title: 'Pre-Viajes Hoy',
      value: kpis?.activePreTripsToday ?? 0,
      subtitle: `${kpis?.approvedPreTripsCount ?? 0} aptos / ${kpis?.blockedPreTripsCount ?? 0} bloqueados`,
      icon: ClipboardCheck,
      iconColor: 'text-[var(--vtx-semanticCryoText)]',
      valueColor: tokens.textPrimary,
    },
    {
      title: 'Cumplimiento SCT',
      value: `${kpis?.sctCompliancePercentage ?? 100}%`,
      subtitle: 'Índice federal de seguridad',
      icon: Activity,
      iconColor: 'text-[var(--vtx-semanticOkText)]',
      valueColor: tokens.semanticOkText,
    },
  ];

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-6 gap-4">
      {cards.map((card, idx) => (
        <div
          key={idx}
          className="p-4 rounded-xl border shadow-sm transition-all"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex items-center justify-between">
            <span
              className="text-xs font-semibold uppercase tracking-wider"
              style={{ color: tokens.textSecondary }}
            >
              {card.title}
            </span>
            <card.icon className={`w-4 h-4 ${card.iconColor}`} />
          </div>
          <div className="mt-2 text-2xl font-bold" style={{ color: card.valueColor }}>
            {card.value}
          </div>
          <div className="mt-1 text-xs" style={{ color: tokens.textMuted }}>
            {card.subtitle}
          </div>
        </div>
      ))}
    </div>
  );
};
