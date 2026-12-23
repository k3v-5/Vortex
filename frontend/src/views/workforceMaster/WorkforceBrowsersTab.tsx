import { FileSpreadsheet, FileText, Calendar, ShieldCheck, Briefcase } from 'lucide-react';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface WorkforceBrowsersTabProps {
  activeBrowserKey: string | null;
  setActiveBrowserKey: (key: string) => void;
  selectedCompanyId: number;
}

export const WorkforceBrowsersTab = ({
  activeBrowserKey,
  setActiveBrowserKey,
  selectedCompanyId,
}: WorkforceBrowsersTabProps) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell title={t('Navegadores Dinámicos Oficiales (Motor Universal Vortex)')}>
      <div className="flex flex-wrap gap-2 mb-4">
        <VortexButton
          variant={activeBrowserKey === 'brw-reporte-trabajadores' ? 'primary' : 'secondary'}
          size="sm"
          onClick={() => setActiveBrowserKey('brw-reporte-trabajadores')}
        >
          <FileSpreadsheet className="w-3.5 h-3.5 mr-1" /> Reporte General Trabajadores
        </VortexButton>

        <VortexButton
          variant={activeBrowserKey === 'brw-reporte-trabajadores-01' ? 'primary' : 'secondary'}
          size="sm"
          onClick={() => setActiveBrowserKey('brw-reporte-trabajadores-01')}
        >
          <FileText className="w-3.5 h-3.5 mr-1" /> Reporte Detallado con Salarios
        </VortexButton>

        <VortexButton
          variant={activeBrowserKey === 'brw-reporte-trabajadores-kardex2' ? 'primary' : 'secondary'}
          size="sm"
          onClick={() => setActiveBrowserKey('brw-reporte-trabajadores-kardex2')}
        >
          <Calendar className="w-3.5 h-3.5 mr-1" /> Kardex Historial de Movimientos
        </VortexButton>

        <VortexButton
          variant={activeBrowserKey === 'brw-reporte-confronta-empleados' ? 'primary' : 'secondary'}
          size="sm"
          onClick={() => setActiveBrowserKey('brw-reporte-confronta-empleados')}
        >
          <ShieldCheck className="w-3.5 h-3.5 mr-1" /> Confronta Empleados IMSS
        </VortexButton>

        <VortexButton
          variant={activeBrowserKey === 'brw-autorizacion-requisicion-personal' ? 'primary' : 'secondary'}
          size="sm"
          onClick={() => setActiveBrowserKey('brw-autorizacion-requisicion-personal')}
        >
          <Briefcase className="w-3.5 h-3.5 mr-1" /> Autorización Requisiciones
        </VortexButton>
      </div>

      {activeBrowserKey ? (
        <div className="mt-4">
          <DynamicBrowserGrid
            browserKey={activeBrowserKey}
            companyId={selectedCompanyId}
          />
        </div>
      ) : (
        <div className="text-center py-12 text-[var(--vtx-textMuted)] border border-dashed border-[var(--vtx-borderStrong)] rounded-xl">
          Seleccione uno de los 5 navegadores dinámicos para cargar la consulta tabular interactiva.
        </div>
      )}
    </VortexBlockShell>
  );
};
