import React from 'react';
import { Plus, CreditCard, Gauge } from 'lucide-react';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type { useCommercialChannelsOperations } from './useCommercialChannelsOperations';

interface CommercialChannelsTabsContentProps {
  activeTab: string;
  ops: ReturnType<typeof useCommercialChannelsOperations>;
}

export const CommercialChannelsTabsContent: React.FC<CommercialChannelsTabsContentProps> = ({
  activeTab,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="mt-6">
      {activeTab === 'canales_venta' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Catálogo de Canales de Venta</h3>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Canales comerciales, esquemas de comisiones estándar y aprobación de acuerdos
              </p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => ops.setIsNewChannelModalOpen(true)}
              icon={Plus}
            >
              Nuevo Canal Comercial
            </VortexButton>
          </div>

          <VortexBlockShell businessRulesKey="commercial" title={t('Directorio Canales Comerciales de Venta')}>
            <DynamicBrowserGrid
              browserKey="canales-venta-grid"
              customTitle="Canales de Venta Registrados"
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'devoluciones' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Causales de Devolución y Notas de Crédito</h3>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Reglas para rechazos de flete, faltantes de mercancía y generación de notas de crédito SAT
              </p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => ops.setIsNewReturnModalOpen(true)}
              icon={Plus}
            >
              Nuevo Tipo de Devolución
            </VortexButton>
          </div>

          <VortexBlockShell title={t('Catálogo de Causales de Devolución')}>
            <DynamicBrowserGrid
              browserKey="tipos-devolucion-grid"
              customTitle="Causales y Políticas de Devolución"
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'ejecutivos_agentes' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Relación Ejecutivos de Cuenta & Agentes Externos</h3>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Asignación de ejecutivos a clientes, porcentajes de comisión compartida y liquidación de agentes
              </p>
            </div>
            <div className="flex gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => ops.setIsRegisterAgentModalOpen(true)}
                icon={Plus}
              >
                Registrar Comisionista
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => ops.setIsAssignExecutiveModalOpen(true)}
                icon={Plus}
              >
                Asignar Ejecutivo a Cliente
              </VortexButton>
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <VortexBlockShell title={t('Cartera de Clientes Asignados a Ejecutivos')}>
              <DynamicBrowserGrid
                browserKey="relacion-ejecutivos-grid"
                customTitle="Ejecutivos por Cliente"
              />
            </VortexBlockShell>

            <VortexBlockShell title={t('Auditoría de Comisiones a Comisionistas Externos')}>
              <DynamicBrowserGrid
                browserKey="reporte-comisionistas-grid"
                customTitle="Comisiones y Balances"
              />
            </VortexBlockShell>
          </div>
        </div>
      )}

      {activeTab === 'remesas' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Control de Remesas entre Terminales</h3>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Envío, custodia, número de guía de valores y acuse de recibo de efectivo operativo
              </p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => ops.setIsNewRemittanceModalOpen(true)}
              icon={Plus}
            >
              Generar Envío de Remesa
            </VortexButton>
          </div>

          <VortexBlockShell title={t('Bitácora de Remesas Operativas')}>
            <DynamicBrowserGrid
              browserKey="reporte-remesas-grid"
              customTitle="Historial de Remesas y Estatus"
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'tarjetas_combustible' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Tarjetas Electrónicas de Combustible y Rendimiento Semanal</h3>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Monederos de diésel asignados por unidad y cálculo de eficiencia km/litro
              </p>
            </div>
            <div className="flex gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => ops.setIsAssignFuelCardModalOpen(true)}
                icon={CreditCard}
              >
                Asignar Tarjeta Monedero
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => ops.setIsLogKmModalOpen(true)}
                icon={Gauge}
              >
                Registrar Km Semanales
              </VortexButton>
            </div>
          </div>

          <VortexBlockShell title={t('Auditoría Semanal de Kilómetros y Rendimiento de Diésel')}>
            <DynamicBrowserGrid
              browserKey="kilometros-semanales-grid"
              customTitle="Consumo de Combustible por Unidad"
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'capacitacion_escuelita' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Academia de Operadores (Escuelita) & Unidades de Negocio</h3>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Nómina formativa de aspirantes, amarradores, y resumen operativo por unidad de negocio
              </p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => ops.setIsNewTraineePeriodModalOpen(true)}
              icon={Plus}
            >
              Nuevo Periodo Capacitación Escuelita
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <VortexBlockShell title="Resumen Diario de Ventas y Comisiones por Operador">
              <DynamicBrowserGrid
                browserKey="resumen-venta-operador-grid"
                customTitle="Productividad Diaria Operadores"
              />
            </VortexBlockShell>

            <VortexBlockShell title={t('Desempeño y Margen Operativo por Unidad de Negocio')}>
              <DynamicBrowserGrid
                browserKey="resumen-unidades-negocio-grid"
                customTitle="Márgenes por Unidad de Negocio"
              />
            </VortexBlockShell>
          </div>
        </div>
      )}
    </div>
  );
};
