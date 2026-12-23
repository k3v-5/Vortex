import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { FiscalConfrontaTabId } from './types';
import { useFiscalConfrontaData } from './useFiscalConfrontaData';
import { useFiscalConfrontaOperations } from './useFiscalConfrontaOperations';
import {
  getBatchesColumns,
  getDiscrepanciesColumns,
  getCedulasColumns,
  getAdjustmentsColumns,
} from './fiscalConfrontaImssColumns';
import {
  getLayoutsColumns,
  getConceptsColumns,
  getTaxesColumns,
  getXmlAuditsColumns,
} from './fiscalConfrontaCatalogAndXmlColumns';

interface FiscalConfrontaTabsContentProps {
  activeTab: FiscalConfrontaTabId;
  data: ReturnType<typeof useFiscalConfrontaData>;
  ops: ReturnType<typeof useFiscalConfrontaOperations>;
}

export const FiscalConfrontaTabsContent: React.FC<FiscalConfrontaTabsContentProps> = ({
  activeTab,
  data,
  ops,
}) => {
  const { t } = useVortexI18n();
  const batchesColumns = getBatchesColumns();
  const discrepanciesColumns = getDiscrepanciesColumns((d) => {
    ops.setSelectedDiscrepancy(d);
    ops.setIsResolveModalOpen(true);
  });
  const cedulasColumns = getCedulasColumns((c) => {
    ops.setSelectedCedula(c);
    ops.setIsPayCedulaModalOpen(true);
  });
  const adjustmentsColumns = getAdjustmentsColumns();
  const layoutsColumns = getLayoutsColumns();
  const conceptsColumns = getConceptsColumns();
  const taxesColumns = getTaxesColumns();
  const xmlAuditsColumns = getXmlAuditsColumns((x) => {
    ops.setSelectedXml(x);
    ops.setIsCancelModalOpen(true);
  });

  return (
    <>
      {activeTab === 'confronta' && (
        <div className="space-y-6">
          <VortexBlockShell
            businessRulesKey="fleet"
            title={t('Lotes de Confronta IMSS vs SUA')}
            subtitle={t('Historial de archivos de emisión procesados con cálculo de variaciones en salario base de cotización')}
          >
            <div className="flex justify-between items-center mb-4">
              <span className="text-xs text-[var(--vtx-textSecondary)]">
                
                {t('Mostrando')} {data.batches.length} lote(s) procesados en la empresa
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setIsBatchModalOpen(true)}
              >
                Procesar Lote Confronta
              </VortexButton>
            </div>

            <VortexDataTable
              columns={batchesColumns}
              data={data.batches}
              emptyMessage="No hay lotes de confronta procesados."
            />
          </VortexBlockShell>

          <VortexBlockShell
            title={t('Discrepancias Detectadas (NSS, Salarios, Movimientos)')}
            subtitle={t('Diferencias detectadas entre el expediente del ERP y la emisión oficial IMSS que requieren conciliación')}
          >
            <VortexDataTable
              columns={discrepanciesColumns}
              data={data.discrepancies}
              emptyMessage="No hay discrepancias pendientes en el sistema."
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'cedulas' && (
        <VortexBlockShell
          title={t('Cédulas de Determinación Bimestral (Cuotas IMSS e Infonavit)')}
          subtitle={t('Determinación analítica de cuotas obrero-patronales, RCV, Guarderías, Riesgo de Trabajo y Amortización Infonavit')}
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {data.cedulas.length} cédula(s) bimestrales registradas
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => ops.setIsCedulaModalOpen(true)}
            >
              Registrar Cédula Bimestral
            </VortexButton>
          </div>

          <VortexDataTable
            columns={cedulasColumns}
            data={data.cedulas}
            emptyMessage="No hay cédulas bimestrales registradas."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'ajuste-anual' && (
        <VortexBlockShell
          title={t('Ajuste Anual de ISR (Sueldos y Salarios)')}
          subtitle={t('Determinación anual de ISR retenido vs causado conforme al Artículo 97 de la Ley del ISR')}
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {data.adjustments.length} registro(s) de ajuste anual
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => ops.setIsAdjustmentModalOpen(true)}
            >
              Nuevo Cálculo Anual ISR
            </VortexButton>
          </div>

          <VortexDataTable
            columns={adjustmentsColumns}
            data={data.adjustments}
            emptyMessage="No hay registros de ajuste anual para este ejercicio."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'layouts' && (
        <VortexBlockShell
          title={t('Motor de Layouts Parametrizados')}
          subtitle={t('Definición de plantillas y estructuras de importación/exportación para sueldos, salarios y layout bancario')}
        >
          <VortexDataTable
            columns={layoutsColumns}
            data={data.layouts}
            emptyMessage="No hay layouts parametrizados en el catálogo."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'conceptos' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Conceptos de Comprobantes Fiscales')}
            subtitle={t('Catálogo de productos y servicios con sus equivalencias de Clave SAT y Tasas de Impuestos por defecto')}
          >
            <VortexDataTable
              columns={conceptsColumns}
              data={data.concepts}
              emptyMessage="No hay conceptos fiscales registrados."
            />
          </VortexBlockShell>

          <VortexBlockShell
            title={t('Catálogo Maestro de Impuestos y Retenciones SAT')}
            subtitle="Tasas de IVA, Retenciones de Flete (4%), ISR y factores de cuota configurados"
          >
            <div className="flex justify-between items-center mb-4">
              <span className="text-xs text-[var(--vtx-textSecondary)]">
                
                {t('Mostrando')} {data.taxes.length} impuesto(s) configurados
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setIsTaxModalOpen(true)}
              >
                Nuevo Impuesto
              </VortexButton>
            </div>

            <VortexDataTable
              columns={taxesColumns}
              data={data.taxes}
              emptyMessage="No hay impuestos configurados en este catálogo."
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'xml-audit' && (
        <VortexBlockShell
          title={t('Auditoría y Validación XML CFDI 4.0')}
          subtitle={t('Inspección criptográfica de sello digital, esquema XSD, estatus ante el SAT y conciliación de cancelaciones')}
        >
          <div className="flex justify-between items-center mb-4">
            <span className="text-xs text-[var(--vtx-textSecondary)]">
              
              {t('Mostrando')} {data.xmlAudits.length} comprobante(s) auditados
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => ops.setIsXmlModalOpen(true)}
            >
              Ingestar XML para Auditoría
            </VortexButton>
          </div>

          <VortexDataTable
            columns={xmlAuditsColumns}
            data={data.xmlAudits}
            emptyMessage="No hay comprobantes auditados en el repositorio."
          />
        </VortexBlockShell>
      )}
    </>
  );
};
