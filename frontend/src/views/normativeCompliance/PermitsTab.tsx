import React from 'react';
import { Plus, Check, ShieldAlert } from 'lucide-react';
import type { SctRegulatoryPermitDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface PermitsTabProps {
  permits: SctRegulatoryPermitDto[];
  columns: VortexDataTableColumn<SctRegulatoryPermitDto>[];
  onOpenNewPermitModal: () => void;
}

export const PermitsTab: React.FC<PermitsTabProps> = ({
  permits,
  columns,
  onOpenNewPermitModal,
}) => {
  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="p-5 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
          <div className="flex items-center justify-between mb-3">
            <h3 className="font-bold text-[var(--vtx-textPrimary)]">Regulación Nacional de Autotransporte (SICT)</h3>
            <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Estándar SICT</span>
          </div>
          <ul className="text-sm space-y-2 text-[var(--vtx-textSecondary)]">
            <li className="flex items-center gap-2">
              <Check className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              <span><strong>Tolerancia de báscula NOM-012:</strong> Margen operativo sobre PBVM autorizado.</span>
            </li>
            <li className="flex items-center gap-2">
              <Check className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              <span><strong>Defectos menores Físico-Mecánica:</strong> Autoriza despacho con reparación programada en 48 horas.</span>
            </li>
            <li className="flex items-center gap-2">
              <Check className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              <span><strong>Conducción continua Horas de Servicio:</strong> 5 horas de manejo continuo con pausa obligatoria de 30 min.</span>
            </li>
            <li className="flex items-center gap-2">
              <Check className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              <span><strong>Descanso mínimo obligatorio:</strong> 8 horas ininterrumpidas entre jornadas de servicio.</span>
            </li>
          </ul>
        </div>

        <div className="p-5 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
          <div className="flex items-center justify-between mb-3">
            <h3 className="font-bold text-[var(--vtx-textPrimary)]">Protocolo de Seguridad Binacional y Cruce Fronterizo</h3>
            <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Seguridad / FAST</span>
          </div>
          <ul className="text-sm space-y-2 text-[var(--vtx-textSecondary)]">
            <li className="flex items-center gap-2">
              <ShieldAlert className="w-4 h-4 text-[var(--vtx-semanticCritText)] shrink-0" />
              <span><strong>Tolerancia de báscula:</strong> Cero sobrepeso permitido en ejes directrices y motrices.</span>
            </li>
            <li className="flex items-center gap-2">
              <ShieldAlert className="w-4 h-4 text-[var(--vtx-semanticCritText)] shrink-0" />
              <span><strong>Cero tolerancia Físico-Mecánica:</strong> Defectos críticos declaran la unidad en Fuera de Servicio.</span>
            </li>
            <li className="flex items-center gap-2">
              <ShieldAlert className="w-4 h-4 text-[var(--vtx-semanticCritText)] shrink-0" />
              <span><strong>Conducción binacional:</strong> Monitoreo continuo de Hours of Service (HOS) y descanso FMCSA.</span>
            </li>
            <li className="flex items-center gap-2">
              <ShieldAlert className="w-4 h-4 text-[var(--vtx-semanticCritText)] shrink-0" />
              <span><strong>Dictamen UVA:</strong> Holograma vigente emitido por Unidad de Verificación Acreditada.</span>
            </li>
          </ul>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-5 space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Padrón de Permisos Federales y Autorizaciones SICT</h2>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Control de vigencias de permisos de carga general, conectividad de doble remolque y cruces FAST
            </p>
          </div>
          <VortexButton
            variant="primary"
            icon={Plus}
            onClick={onOpenNewPermitModal}
          >
            Registrar Permiso SICT
          </VortexButton>
        </div>

        <VortexDataTable
          data={permits}
          columns={columns}
          emptyMessage="No hay permisos registrados."
        />
      </div>
    </div>
  );
};
