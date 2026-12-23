import React from 'react';
import {
  AutomotiveDealerDto,
  DealerClientRelationshipDto,
  DealerTransitUnitDto,
  FreightOrderPricingDto,
  CommercialAgreementPricingDto,
  DirectPaymentAgreementDto,
  LogisticsProjectDto,
  DistributionPlacementOrderDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { Plus } from 'lucide-react';

interface DealerNetworkTabsProps {
  activeTab: string;
  dealers: AutomotiveDealerDto[];
  relationships: DealerClientRelationshipDto[];
  transitUnits: DealerTransitUnitDto[];
  orderPricings: FreightOrderPricingDto[];
  commercialAgreements: CommercialAgreementPricingDto[];
  directPaymentAgreements: DirectPaymentAgreementDto[];
  projects: LogisticsProjectDto[];
  placements: DistributionPlacementOrderDto[];

  dealerColumns: VortexDataTableColumn<AutomotiveDealerDto>[];
  relationshipColumns: VortexDataTableColumn<DealerClientRelationshipDto>[];
  transitColumns: VortexDataTableColumn<DealerTransitUnitDto>[];
  pricingColumns: VortexDataTableColumn<FreightOrderPricingDto>[];
  agreementColumns: VortexDataTableColumn<CommercialAgreementPricingDto>[];
  directPaymentColumns: VortexDataTableColumn<DirectPaymentAgreementDto>[];
  projectColumns: VortexDataTableColumn<LogisticsProjectDto>[];
  placementColumns: VortexDataTableColumn<DistributionPlacementOrderDto>[];

  onOpenDealerModal: () => void;
  onOpenRelationshipModal: () => void;
  onOpenTransitModal: () => void;
  onOpenPricingModal: () => void;
  onOpenAgreementModal: () => void;
  onOpenDirectPaymentModal: () => void;
  onOpenProjectModal: () => void;
  onOpenPlacementModal: () => void;
}

export const DealerNetworkTabs: React.FC<DealerNetworkTabsProps> = ({
  activeTab,
  dealers,
  relationships,
  transitUnits,
  orderPricings,
  commercialAgreements,
  directPaymentAgreements,
  projects,
  placements,
  dealerColumns,
  relationshipColumns,
  transitColumns,
  pricingColumns,
  agreementColumns,
  directPaymentColumns,
  projectColumns,
  placementColumns,
  onOpenDealerModal,
  onOpenRelationshipModal,
  onOpenTransitModal,
  onOpenPricingModal,
  onOpenAgreementModal,
  onOpenDirectPaymentModal,
  onOpenProjectModal,
  onOpenPlacementModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'distribuidores' && (
        <VortexBlockShell
          businessRulesKey="commercial"
          blockId="blk-dealers"
          title={t('Catálogo de Distribuidores Automotrices y Concesionarios')}
          subtitle="Red nacional de concesionarios, marcas comerciales y bahías de recepción"
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {dealers.length} concesionario(s)
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenDealerModal}
            >
              Nuevo Concesionario
            </VortexButton>
          </div>
          <VortexDataTable<AutomotiveDealerDto>
            columns={dealerColumns}
            data={dealers}
            emptyMessage="No hay concesionarios registrados."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'relaciones' && (
        <VortexBlockShell
          blockId="blk-relationships"
          title="Relaciones Distribuidor - Clientes Beneficiarios"
          subtitle="Vínculos comerciales, orígenes y destinos SAT con asignación preferente"
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {relationships.length} relación(es) cliente-concesionario
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenRelationshipModal}
            >
              Asociar Cliente
            </VortexButton>
          </div>
          <VortexDataTable<DealerClientRelationshipDto>
            columns={relationshipColumns}
            data={relationships}
            emptyMessage="No hay relaciones de clientes registradas."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'transito' && (
        <VortexBlockShell
          blockId="blk-transits"
          title="Seguimiento de Unidades y Vehículos en Tránsito a Concesionario"
          subtitle="Rastreo en tiempo real de tractos, remolques y nodrizas con fecha estimada de arribo"
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {transitUnits.length} unidad(es) registradas
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenTransitModal}
            >
              Registrar Unidad en Tránsito
            </VortexButton>
          </div>
          <VortexDataTable<DealerTransitUnitDto>
            columns={transitColumns}
            data={transitUnits}
            emptyMessage="No hay unidades en tránsito actualmente."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'precios' && (
        <VortexBlockShell
          blockId="blk-pricings"
          title={t('Liquidación de Fletes, Importes de Pedido y Prefacturación')}
          subtitle={t('Cálculo impositivo estricto (16% IVA SAT, 4% Retención flete) con bitácora de auditoría')}
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {orderPricings.length} prefactura(s)
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenPricingModal}
            >
              Nueva Prefactura
            </VortexButton>
          </div>
          <VortexDataTable<FreightOrderPricingDto>
            columns={pricingColumns}
            data={orderPricings}
            emptyMessage="No hay prefacturas ni precios de pedidos registrados."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'convenios' && (
        <VortexBlockShell
          blockId="blk-agreements"
          title={t('Convenios Comerciales y Tarifas Pactadas por Cliente')}
          subtitle="Tarifas acordadas por ruta, porcentaje de bono B1 y gastos de sobrecargo de diésel"
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {commercialAgreements.length} convenio(s) activo(s)
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenAgreementModal}
            >
              
              {t('Nuevo Convenio')}
            </VortexButton>
          </div>
          <VortexDataTable<CommercialAgreementPricingDto>
            columns={agreementColumns}
            data={commercialAgreements}
            emptyMessage="No hay convenios comerciales activos."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'pagos_proyectos' && (
        <div className="space-y-6">
          <VortexBlockShell
            blockId="blk-direct-payments"
            title={t('Convenios de Pago Directo y Líneas de Crédito Autorizadas')}
            subtitle={t('Acuerdos corporativos con dispersión y liquidación directa')}
          >
            <div className="flex justify-between items-center mb-4">
              <span className="text-xs text-[var(--vtx-textSecondary)]">
                
                {t('Mostrando')} {directPaymentAgreements.length} convenio(s) de pago directo
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenDirectPaymentModal}
              >
                Nuevo Pago Directo
              </VortexButton>
            </div>
            <VortexDataTable<DirectPaymentAgreementDto>
              columns={directPaymentColumns}
              data={directPaymentAgreements}
              emptyMessage="No hay convenios de pago directo registrados."
            />
          </VortexBlockShell>

          <VortexBlockShell
            blockId="blk-projects"
            title="Proyectos Logísticos y Cuentas Clave Especiales"
            subtitle={t('Gestión de proyectos multimodales y asignaciones dedicadas de nodrizas')}
          >
            <div className="flex justify-between items-center mb-4">
              <span className="text-xs text-[var(--vtx-textSecondary)]">
                
                {t('Mostrando')} {projects.length} proyecto(s)
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenProjectModal}
              >
                Nuevo Proyecto
              </VortexButton>
            </div>
            <VortexDataTable<LogisticsProjectDto>
              columns={projectColumns}
              data={projects}
              emptyMessage="No hay proyectos registrados."
            />
          </VortexBlockShell>

          <VortexBlockShell
            blockId="blk-placements"
            title={t('Colocaciones y Despachos de Nodrizas de Distribución')}
            subtitle={t('Despacho físico de tractocamiones y nodrizas colocadas en patios de distribuidores')}
          >
            <div className="flex justify-between items-center mb-4">
              <span className="text-xs text-[var(--vtx-textSecondary)]">
                
                {t('Mostrando')} {placements.length} colocación(es)
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenPlacementModal}
              >
                Nueva Colocación
              </VortexButton>
            </div>
            <VortexDataTable<DistributionPlacementOrderDto>
              columns={placementColumns}
              data={placements}
              emptyMessage="No hay colocaciones registradas."
            />
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
