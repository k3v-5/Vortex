import React from 'react';
import { Plus, Lock } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexEmptyState,
  VortexDataTable,
  type VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type {
  TelecomTabKey,
  TelecomDataPlanDto,
  TelecomAccountDto,
  TelecomMobileAppAccessDto,
  TelecomBusinessLineDto,
  CreateOrUpdateTelecomAccountPayload,
  CreateOrUpdateTelecomDataPlanPayload,
  ConfigureTelecomMobileAppAccessPayload,
} from './types';

interface TelecomEnterpriseTabsProps {
  activeTab: TelecomTabKey;
  plans: TelecomDataPlanDto[];
  accounts: TelecomAccountDto[];
  setAccountForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomAccountPayload>>;
  setShowAccountModal: (show: boolean) => void;
  setPlanForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomDataPlanPayload>>;
  setShowPlanModal: (show: boolean) => void;

  appAccesses: TelecomMobileAppAccessDto[];
  appAccessColumns: VortexDataTableColumn<TelecomMobileAppAccessDto>[];
  setAppAccessForm: React.Dispatch<React.SetStateAction<ConfigureTelecomMobileAppAccessPayload>>;
  setShowAppAccessModal: (show: boolean) => void;

  businessLines: TelecomBusinessLineDto[];
  businessLineColumns: VortexDataTableColumn<TelecomBusinessLineDto>[];

  browserSelection: string;
  setBrowserSelection: (val: string) => void;
}

export const TelecomEnterpriseTabs: React.FC<TelecomEnterpriseTabsProps> = ({
  activeTab,
  plans,
  accounts,
  setAccountForm,
  setShowAccountModal,
  setPlanForm,
  setShowPlanModal,
  appAccesses,
  appAccessColumns,
  setAppAccessForm,
  setShowAppAccessModal,
  businessLines,
  businessLineColumns,
  browserSelection,
  setBrowserSelection,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'plans' && (
        <div className="space-y-6">
          <div className="flex items-center justify-between">
            <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
              Cuentas Corporativas & Paquetes de Datos
            </h3>
            <div className="flex gap-2">
              <VortexButton
                variant="ghost"
                size="sm"
                icon={Plus}
                onClick={() => {
                  setAccountForm({
                    id: null,
                    accountNumber: '',
                    description: '',
                    carrierName: '',
                    isParentAccount: true,
                    parentAccountId: null,
                  });
                  setShowAccountModal(true);
                }}
              >
                
                {t('Nueva Cuenta')}
              </VortexButton>
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Plus}
                onClick={() => {
                  setPlanForm({
                    id: null,
                    telecomAccountId: accounts[0]?.id || 0,
                    planName: '',
                    monthlyRentPrice: 0,
                    includedDataGigabytes: 0,
                    smsIncluded: '',
                    nationalMinutes: '',
                    vpnOrCommunityMinutes: '',
                    roamingNorthAmericaIncluded: false,
                  });
                  setShowPlanModal(true);
                }}
              >
                Nuevo Plan
              </VortexButton>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {plans.map((p) => (
              <div
                key={p.id}
                className="p-5 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-3"
              >
                <div className="flex justify-between items-start">
                  <div>
                    <h4 className="font-bold text-[var(--vtx-textPrimary)] text-base">{p.planName}</h4>
                    <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                      ID Plan: #{p.id}
                    </span>
                  </div>
                  <span className="text-xl font-bold font-mono text-[var(--vtx-accentPrimary)]">
                    ${p.monthlyRentPrice.toFixed(2)}
                    <span className="text-xs text-[var(--vtx-textSecondary)] font-normal"> /mes</span>
                  </span>
                </div>

                <div className="space-y-1.5 text-xs text-[var(--vtx-textSecondary)] pt-2 border-t border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between">
                    <span>Datos incluidos:</span>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{p.includedDataGigabytes} GB</span>
                  </div>
                  <div className="flex justify-between">
                    <span>Llamadas & SMS:</span>
                    <span className="font-medium">{p.nationalMinutes}</span>
                  </div>
                  <div className="flex justify-between">
                    <span>Comunidad VPN:</span>
                    <span className="font-medium">{p.vpnOrCommunityMinutes}</span>
                  </div>
                  <div className="flex justify-between">
                    <span>Roaming EUA / Canadá:</span>
                    <span className={p.roamingNorthAmericaIncluded ? 'text-[var(--vtx-semanticOkText)] font-medium' : 'text-[var(--vtx-textMuted)]'}>
                      {p.roamingNorthAmericaIncluded ? 'Incluido' : 'No incluido'}
                    </span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'app-access' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <Lock className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
                Credenciales de Operadores & Bloqueo IMEI
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
                Regla de seguridad: la app móvil institucional rechaza cualquier intento de sesión cuyo IMEI no coincida con el hardware registrado.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => {
                setAppAccessForm({
                  id: null,
                  workerId: 0,
                  workerNumber: '',
                  workerFullName: '',
                  appUsername: '',
                  registeredImei: '',
                  isAccessGranted: false,
                  appVersionInstalled: '',
                  mustResetPasswordOnNextLogin: false,
                  newPassword: '',
                });
                setShowAppAccessModal(true);
              }}
            >
              Configurar Acceso
            </VortexButton>
          </div>

          {appAccesses.length === 0 ? (
            <VortexEmptyState
              title="Sin credenciales configuradas"
              description="No hay accesos a la app móvil registrados."
            />
          ) : (
            <VortexDataTable<TelecomMobileAppAccessDto>
              data={appAccesses}
              columns={appAccessColumns}
              emptyMessage="No hay accesos a la app móvil registrados."
            />
          )}
        </div>
      )}

      {activeTab === 'business-lines' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
              Líneas y Sub-líneas de Negocio Operativas
            </h3>
          </div>

          {businessLines.length === 0 ? (
            <VortexEmptyState
              title="Sin líneas de negocio"
              description="No se encuentran líneas de negocio registradas."
            />
          ) : (
            <VortexDataTable<TelecomBusinessLineDto>
              data={businessLines}
              columns={businessLineColumns}
              emptyMessage="No se encuentran líneas de negocio registradas."
            />
          )}
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="space-y-4">
          <div className="flex flex-wrap items-center gap-3">
            <span className="text-sm font-medium text-[var(--vtx-textPrimary)]">Seleccionar Reporte:</span>
            <div className="w-96">
              <VortexSelect
                value={browserSelection}
                onChange={(val) => setBrowserSelection(String(val))}
                options={[
                  { value: 'brw-reporte-telefonia', label: 'Reporte General de Telefonía y Asignaciones' },
                  { value: 'brw-config-id-grupo-whatsapp-por-reglas-usuario', label: 'Configuración de Grupos WhatsApp por Reglas' },
                  { value: 'brw-notificaciones', label: 'Bitácora Central de Notificaciones y Alertas Operativas' },
                ]}
              />
            </div>
          </div>

          <div className="border border-[var(--vtx-borderDefault)] rounded-lg p-2 bg-[var(--vtx-bgCanvas)]">
            <DynamicBrowserGrid browserKey={browserSelection} />
          </div>
        </div>
      )}
    </>
  );
};
