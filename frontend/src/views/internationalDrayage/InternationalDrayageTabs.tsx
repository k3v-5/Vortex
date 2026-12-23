import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type { InternationalDrayageTabId } from './types';
import type {
  DrayageTransferTripDto,
  InterchangeContractTirDto,
  CustomsPedimentoRegistrationDto,
  CrossBorderBridgeTollRecordDto,
  InternationalFreightInvoiceDto
} from '../../types/modular-engine';

interface TabsContentProps {
  activeTab: InternationalDrayageTabId;
  trips: DrayageTransferTripDto[];
  interchanges: InterchangeContractTirDto[];
  pedimentos: CustomsPedimentoRegistrationDto[];
  bridgeTolls: CrossBorderBridgeTollRecordDto[];
  invoices: InternationalFreightInvoiceDto[];

  tripColumns: VortexDataTableColumn<DrayageTransferTripDto>[];
  interchangeColumns: VortexDataTableColumn<InterchangeContractTirDto>[];
  pedimentoColumns: VortexDataTableColumn<CustomsPedimentoRegistrationDto>[];
  tollColumns: VortexDataTableColumn<CrossBorderBridgeTollRecordDto>[];
  invoiceColumns: VortexDataTableColumn<InternationalFreightInvoiceDto>[];

  onOpenTripModal: () => void;
  onOpenTirModal: () => void;
  onOpenPedimentoModal: () => void;
  onOpenTollModal: () => void;
  onOpenInvoiceModal: () => void;
}

export const InternationalDrayageTabs: React.FC<TabsContentProps> = ({
  activeTab,
  trips,
  interchanges,
  pedimentos,
  bridgeTolls,
  invoices,
  tripColumns,
  interchangeColumns,
  pedimentoColumns,
  tollColumns,
  invoiceColumns,
  onOpenTripModal,
  onOpenTirModal,
  onOpenPedimentoModal,
  onOpenTollModal,
  onOpenInvoiceModal,
}) => {
  return (
    <>
      {activeTab === 'trips' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden space-y-4 p-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Transfer Trips & Cruces Drayage</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Movimientos transfronterizos entre patios MX y terminals US (Laredo, Pharr, Colombia, Zaragoza)</p>
            </div>
            <VortexButton
              onClick={onOpenTripModal}
              variant="primary"
              icon={Plus}
            >
              Nuevo Cruce Drayage
            </VortexButton>
          </div>

          <VortexDataTable
            columns={tripColumns}
            data={trips}
            rowKey="id"
            emptyMessage="No hay movimientos transfer registrados."
          />
        </div>
      )}

      {activeTab === 'interchanges' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden space-y-4 p-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Convenios de Intercambio (TIR - Trailer Interchange Receipt)</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Control de cajas extranjeras, sellos Seguridad ISO 17712, condición física y cobro de demoras</p>
            </div>
            <VortexButton
              onClick={onOpenTirModal}
              variant="primary"
              icon={Plus}
            >
              Registrar TIR
            </VortexButton>
          </div>

          <VortexDataTable
            columns={interchangeColumns}
            data={interchanges}
            rowKey="id"
            emptyMessage="No hay convenios TIR registrados."
          />
        </div>
      )}

      {activeTab === 'pedimentos' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden space-y-4 p-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Pedimentos de Despacho Aduanal SAT</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Trazabilidad aduanal SAT, claves A1/IN/RT, validación DODA y cruces por patente</p>
            </div>
            <VortexButton
              onClick={onOpenPedimentoModal}
              variant="primary"
              icon={Plus}
            >
              Registrar Pedimento
            </VortexButton>
          </div>

          <VortexDataTable
            columns={pedimentoColumns}
            data={pedimentos}
            rowKey="id"
            emptyMessage="No hay pedimentos registrados."
          />
        </div>
      )}

      {activeTab === 'bridge-tolls' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden space-y-4 p-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Peajes de Puentes Internacionales</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Liquidación y control de peajes en World Trade Bridge, Colombia, Pharr y transponders</p>
            </div>
            <VortexButton
              onClick={onOpenTollModal}
              variant="primary"
              icon={Plus}
            >
              Registrar Peaje
            </VortexButton>
          </div>

          <VortexDataTable
            columns={tollColumns}
            data={bridgeTolls}
            rowKey="id"
            emptyMessage="No hay peajes de puente registrados."
          />
        </div>
      )}

      {activeTab === 'invoices' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden space-y-4 p-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Facturación de Flete Internacional y Servicios Transfronterizos</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Emisión de CFDIs con Complemento Carta Porte 3.1 & Comercio Exterior 2.0 y aplicación de tasa 0% IVA (Art. 29 LIVA)</p>
            </div>
            <VortexButton
              onClick={onOpenInvoiceModal}
              variant="primary"
              icon={Plus}
            >
              Emitir Factura Internacional
            </VortexButton>
          </div>

          <VortexDataTable
            columns={invoiceColumns}
            data={invoices}
            rowKey="id"
            emptyMessage="No hay facturas internacionales emitidas."
          />
        </div>
      )}
    </>
  );
};
