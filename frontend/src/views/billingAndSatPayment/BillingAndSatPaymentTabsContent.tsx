import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import type { BillingAndSatPaymentTab } from './types';
import type { useBillingAndSatPaymentData } from './useBillingAndSatPaymentData';
import {
  createNotesColumns,
  conceptsColumns,
  paymentTermsColumns,
  clientPoliciesColumns,
  cancellationsColumns,
  complementsColumns,
} from './billingAndSatPaymentColumns';

interface BillingAndSatPaymentTabsContentProps {
  activeTab: BillingAndSatPaymentTab;
  data: ReturnType<typeof useBillingAndSatPaymentData>;
  onStampNote: (noteId: number) => void;
}

export const BillingAndSatPaymentTabsContent: React.FC<BillingAndSatPaymentTabsContentProps> = ({
  activeTab,
  data,
  onStampNote,
}) => {
  const { t: vt } = useVortexI18n();
  const { notes, concepts, paymentTerms, clientPolicies, cancellations, complements, searchTerm } = data;

  return (
    <>
      {activeTab === 'notas' && (
        <VortexBlockShell
          blockId="blk-notas-credito"
          code="BIL-SAT-02"
          businessRulesKey="Billing.SatPayment"
          title="Notas de Crédito y Cargo Fiscales (CFDI 4.0)"
          subtitle={vt('Ajustes comerciales, bonificaciones y penalizaciones vinculadas a comprobantes de ingreso.')}
        >
          {notes.length === 0 ? (
            <VortexEmptyState title={vt('Sin registros')} description="No se encontraron notas de crédito o cargo registradas en este periodo." />
          ) : (
            <VortexDataTable
              columns={createNotesColumns(onStampNote)}
              data={notes.filter(
                (n) =>
                  n.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  n.customerBusinessName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  n.customerRfc.toLowerCase().includes(searchTerm.toLowerCase())
              )}
              emptyMessage="No se encontraron notas de crédito o cargo coincidentes."
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'conceptos' && (
        <VortexBlockShell
          blockId="blk-conceptos-sat"
          code="BIL-SAT-03"
          title={vt('Catálogo de Conceptos y Partidas Homologadas SAT')}
          subtitle={vt('Homologación de claves de producto/servicio SAT y unidades de medida fiscales.')}
        >
          {concepts.length === 0 ? (
            <VortexEmptyState title={vt('Sin registros')} description="No se han registrado conceptos de facturación en el catálogo." />
          ) : (
            <VortexDataTable
              columns={conceptsColumns}
              data={concepts.filter(
                (c) =>
                  c.conceptCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  c.conceptName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  c.satProductServiceCode.includes(searchTerm)
              )}
              emptyMessage="No se encontraron conceptos coincidentes."
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'formas_pago' && (
        <VortexBlockShell
          blockId="blk-formas-pago"
          code="BIL-SAT-04"
          title={vt('Catálogo SAT de Formas, Métodos y Modalidades de Pago')}
          subtitle={vt('Configuración de formas de pago 01/03/99 y plazos de crédito operativo.')}
        >
          {paymentTerms.length === 0 ? (
            <VortexEmptyState title={vt('Sin registros')} description="No se han cargado términos de pago en el sistema." />
          ) : (
            <VortexDataTable
              columns={paymentTermsColumns}
              data={paymentTerms.filter(
                (t) =>
                  t.code.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  t.description.toLowerCase().includes(searchTerm.toLowerCase())
              )}
              emptyMessage="No se encontraron términos de pago coincidentes."
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'politicas_clientes' && (
        <VortexBlockShell
          blockId="blk-politicas-clientes"
          code="BIL-SAT-05"
          title={vt('Matriz de Parámetros y Frecuencia de Facturación por Cliente')}
          subtitle="Reglas de timbrado previo, prefactura y bloqueo de despacho sin CFDI."
        >
          {clientPolicies.length === 0 ? (
            <VortexEmptyState title={vt('Sin registros')} description="No se han configurado parámetros de timbrado para clientes." />
          ) : (
            <VortexDataTable
              columns={clientPoliciesColumns}
              data={clientPolicies.filter(
                (p) =>
                  p.customerRfc.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  p.customerName.toLowerCase().includes(searchTerm.toLowerCase())
              )}
              emptyMessage="No se encontraron parámetros de timbrado coincidentes."
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'cancelaciones' && (
        <VortexBlockShell
          blockId="blk-cancelaciones-sat"
          code="BIL-SAT-06"
          title={vt('Bitácora y Monitoreo de Solicitudes de Cancelación SAT')}
          subtitle="Trazabilidad del plazo fiscal de 72 horas para aceptación del receptor."
        >
          {cancellations.length === 0 ? (
            <VortexEmptyState title={vt('Sin registros')} description="No hay solicitudes de cancelación fiscal registradas." />
          ) : (
            <VortexDataTable
              columns={cancellationsColumns}
              data={cancellations.filter(
                (c) =>
                  c.documentUuid.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  c.documentFolio.toLowerCase().includes(searchTerm.toLowerCase())
              )}
              emptyMessage="No se encontraron solicitudes de cancelación coincidentes."
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'complementos' && (
        <VortexBlockShell
          blockId="blk-complementos-rep"
          code="BIL-SAT-07"
          title={vt('Auditoría de Complementos de Pago REP y Relación con Contrarrecibos')}
          subtitle={vt('Conciliación entre contrarrecibos de cobranza y complementos de pago REP 2.0.')}
        >
          {complements.length === 0 ? (
            <VortexEmptyState title={vt('Sin registros')} description="No se han vinculado complementos de pago ni contrarrecibos." />
          ) : (
            <VortexDataTable
              columns={complementsColumns}
              data={complements.filter(
                (comp) =>
                  comp.invoiceFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  (comp.relatedContraReceiptFolio &&
                    comp.relatedContraReceiptFolio.toLowerCase().includes(searchTerm.toLowerCase()))
              )}
              emptyMessage="No se encontraron complementos vinculados coincidentes."
            />
          )}
        </VortexBlockShell>
      )}
    </>
  );
};
