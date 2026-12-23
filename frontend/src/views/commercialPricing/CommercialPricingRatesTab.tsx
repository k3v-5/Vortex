import React from 'react';
import { TrendingUp, DollarSign } from 'lucide-react';
import {
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  PricingRatePerKilometerConfigDto,
  CommercialManeuverRateDto,
} from '../../types/modular-engine';

interface CommercialPricingRatesTabProps {
  tokens: any;
  rateConfigs: PricingRatePerKilometerConfigDto[];
  maneuverRates: CommercialManeuverRateDto[];
  rateConfigsColumns: VortexDataTableColumn<PricingRatePerKilometerConfigDto>[];
  maneuverRatesColumns: VortexDataTableColumn<CommercialManeuverRateDto>[];
}

export const CommercialPricingRatesTab: React.FC<CommercialPricingRatesTabProps> = ({
  tokens,
  rateConfigs,
  maneuverRates,
  rateConfigsColumns,
  maneuverRatesColumns,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <div
        className="p-5 rounded-xl border space-y-4"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div className="flex items-center justify-between">
          <h3 className="font-bold flex items-center space-x-2" style={{ color: tokens.textPrimary }}>
            <TrendingUp className="h-5 w-5" style={{ color: tokens.accentPrimary }} />
            <span>Matriz de Tarifas por Kilómetro</span>
          </h3>
          <span
            className="text-xs px-2 py-0.5 rounded-full font-bold border"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textPrimary,
            }}
          >
            {rateConfigs.length}  {t('Registros')}
          </span>
        </div>

        <VortexDataTable
          columns={rateConfigsColumns}
          data={rateConfigs}
          emptyMessage="No hay tarifas por kilómetro configuradas."
        />
      </div>

      <div
        className="p-5 rounded-xl border space-y-4"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div className="flex items-center justify-between">
          <h3 className="font-bold flex items-center space-x-2" style={{ color: tokens.textPrimary }}>
            <DollarSign className="h-5 w-5" style={{ color: tokens.accentSecondary }} />
            <span>Tarifario de Maniobras & Accesorios</span>
          </h3>
          <span
            className="text-xs px-2 py-0.5 rounded-full font-bold border"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textPrimary,
            }}
          >
            {maneuverRates.length} Conceptos
          </span>
        </div>

        <VortexDataTable
          columns={maneuverRatesColumns}
          data={maneuverRates}
          emptyMessage="No hay tarifas de maniobra configuradas."
        />
      </div>
    </div>
  );
};
