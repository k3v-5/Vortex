import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface GroupAndMetricModalsProps {
  showGroupModal: boolean;
  setShowGroupModal: (show: boolean) => void;
  newGroupCode: string;
  setNewGroupCode: (val: string) => void;
  newGroupName: string;
  setNewGroupName: (val: string) => void;
  newGroupArea: string;
  setNewGroupArea: (val: string) => void;
  newGroupDesc: string;
  setNewGroupDesc: (val: string) => void;
  handleCreateGroup: () => Promise<void>;

  showMetricModal: boolean;
  setShowMetricModal: (show: boolean) => void;
  newMetricCode: string;
  setNewMetricCode: (val: string) => void;
  newMetricName: string;
  setNewMetricName: (val: string) => void;
  newMetricCat: string;
  setNewMetricCat: (val: string) => void;
  newMetricFormula: string;
  setNewMetricFormula: (val: string) => void;
  newMetricUnit: string;
  setNewMetricUnit: (val: string) => void;
  newMetricTarget: string;
  setNewMetricTarget: (val: string) => void;
  handleCreateMetric: () => Promise<void>;

  showBiQueryModal: boolean;
  setShowBiQueryModal: (show: boolean) => void;
  biCategory: string;
  setBiCategory: (val: string) => void;
  biUserPrompt: string;
  setBiUserPrompt: (val: string) => void;
  handleExecuteBiQuery: () => Promise<void>;
}

export const AutomatedReportsBiGroupAndMetricModals: React.FC<GroupAndMetricModalsProps> = ({
  showGroupModal,
  setShowGroupModal,
  newGroupCode,
  setNewGroupCode,
  newGroupName,
  setNewGroupName,
  newGroupArea,
  setNewGroupArea,
  newGroupDesc,
  setNewGroupDesc,
  handleCreateGroup,

  showMetricModal,
  setShowMetricModal,
  newMetricCode,
  setNewMetricCode,
  newMetricName,
  setNewMetricName,
  newMetricCat,
  setNewMetricCat,
  newMetricFormula,
  setNewMetricFormula,
  newMetricUnit,
  setNewMetricUnit,
  newMetricTarget,
  setNewMetricTarget,
  handleCreateMetric,

  showBiQueryModal,
  setShowBiQueryModal,
  biCategory,
  setBiCategory,
  biUserPrompt,
  setBiUserPrompt,
  handleExecuteBiQuery,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showGroupModal}
        onClose={() => setShowGroupModal(false)}
        title={t('Crear Grupo de Tablero Gráfico')}
        subtitle={t('Agrupa gráficas ejecutivas por área de responsabilidad de negocio.')}
        maxWidthClass="max-w-md"
      >
        <div className="space-y-4">
          <div>
            <VortexValidatedInput
              label="Código del Grupo"
              value={newGroupCode}
              onChange={setNewGroupCode}
              placeholder="ej. GRP-FINANZAS-01"
            />
          </div>

          <div>
            <VortexValidatedInput
              label="Nombre del Tablero"
              value={newGroupName}
              onChange={setNewGroupName}
              placeholder="ej. Tablero Ejecutivo Financiero"
            />
          </div>

          <div>
            <label className="text-xs font-medium block mb-1">Área Operativa</label>
            <VortexSelect
              value={newGroupArea}
              onChange={(val) => setNewGroupArea(val)}
            >
              <option value="TRÁFICO">TRÁFICO</option>
              <option value="TALLER">TALLER</option>
              <option value="FINANZAS">FINANZAS</option>
              <option value="COMBUSTIBLE">COMBUSTIBLE</option>
              <option value="RECURSOS_HUMANOS">RECURSOS HUMANOS</option>
            </VortexSelect>
          </div>

          <div>
            <VortexValidatedInput
              label="Descripción del Tablero"
              value={newGroupDesc}
              onChange={setNewGroupDesc}
              placeholder="Objetivo principal del tablero"
            />
          </div>

          <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
            <VortexButton variant="ghost" onClick={() => setShowGroupModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateGroup}>
              Crear Tablero
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showMetricModal}
        onClose={() => setShowMetricModal(false)}
        title="Registrar Métrica e Indicador Analítico"
        subtitle={t('Defina fórmulas estándar y metas de rendimiento para el motor BI.')}
        maxWidthClass="max-w-md"
      >
        <div className="space-y-4">
          <div>
            <VortexValidatedInput
              label="Código de Métrica"
              value={newMetricCode}
              onChange={setNewMetricCode}
              placeholder="ej. KPI-CPK-FLOTA"
            />
          </div>

          <div>
            <VortexValidatedInput
              label="Nombre del Indicador"
              value={newMetricName}
              onChange={setNewMetricName}
              placeholder="ej. Costo Ponderado por Kilómetro"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="text-xs font-medium block mb-1">{t('Categoría')}</label>
              <VortexSelect
                value={newMetricCat}
                onChange={(val) => setNewMetricCat(val)}
              >
                <option value="OPERACIONES">OPERACIONES</option>
                <option value="FINANZAS">FINANZAS</option>
                <option value="MANTENIMIENTO">MANTENIMIENTO</option>
                <option value="RECURSOS_HUMANOS">RECURSOS HUMANOS</option>
              </VortexSelect>
            </div>
            <div>
              <VortexValidatedInput
                label={t('Unidad de Medida')}
                value={newMetricUnit}
                onChange={setNewMetricUnit}
                placeholder="MXN/KM"
              />
            </div>
          </div>

          <div>
            <VortexValidatedInput
              label="Fórmula o Expresión"
              value={newMetricFormula}
              onChange={setNewMetricFormula}
              placeholder={t('CostoTotal / KmTotales')}
            />
          </div>

          <div>
            <VortexValidatedInput
              label="Valor Meta (Target Benchmark)"
              value={newMetricTarget}
              onChange={setNewMetricTarget}
              placeholder="22.50"
            />
          </div>

          <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
            <VortexButton variant="ghost" onClick={() => setShowMetricModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateMetric}>
              Guardar Métrica
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showBiQueryModal}
        onClose={() => setShowBiQueryModal(false)}
        title={t('Ejecutar Consulta Analítica Asistida')}
        subtitle={t('Analice tendencias operativas y obtenga resúmenes ejecutivos inmediatos.')}
        maxWidthClass="max-w-lg"
      >
        <div className="space-y-4">
          <div>
            <label className="text-xs font-medium block mb-1">Categoría de Análisis</label>
            <VortexSelect
              value={biCategory}
              onChange={(val) => setBiCategory(val)}
            >
              <option value="RENDIMIENTO_FLOTA">RENDIMIENTO DE FLOTA</option>
              <option value="COMBUSTIBLE">COMBUSTIBLE Y EFICIENCIA</option>
              <option value="RENTABILIDAD">RENTABILIDAD Y COSTOS</option>
              <option value="DESPACHOS">TIEMPOS DE DESPACHO Y ENTREGA</option>
            </VortexSelect>
          </div>

          <div>
            <label className="text-xs font-medium block mb-1">Consulta o Instrucción Analítica</label>
            <VortexTextarea
              value={biUserPrompt}
              onChange={(val) => setBiUserPrompt(val)}
              rows={4}
              placeholder={t('Describa qué indicador o periodo desea analizar (ej. Comparar el consumo de diesel y costos de neumáticos en la ruta Norte en el último mes)...')}
            />
          </div>

          <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
            <VortexButton variant="ghost" onClick={() => setShowBiQueryModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleExecuteBiQuery}>
              Ejecutar Análisis
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
