import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateBroadcastNoticeCommand,
  CreateTechnicalDocumentationCommand,
  CreateStatusColorCommand,
  PasswordRecoveryRequestCommand,
} from './types';

interface SystemAdminNoticeAndDocModalsProps {
  isNoticeModalOpen: boolean;
  setIsNoticeModalOpen: (open: boolean) => void;
  noticeForm: CreateBroadcastNoticeCommand;
  setNoticeForm: React.Dispatch<React.SetStateAction<CreateBroadcastNoticeCommand>>;
  handleCreateNotice: (e: React.FormEvent) => Promise<void>;

  isTechnicalDocModalOpen: boolean;
  setIsTechnicalDocModalOpen: (open: boolean) => void;
  technicalDocForm: CreateTechnicalDocumentationCommand;
  setTechnicalDocForm: React.Dispatch<React.SetStateAction<CreateTechnicalDocumentationCommand>>;
  handleCreateTechnicalDoc: (e: React.FormEvent) => Promise<void>;

  isColorModalOpen: boolean;
  setIsColorModalOpen: (open: boolean) => void;
  colorForm: CreateStatusColorCommand;
  setColorForm: React.Dispatch<React.SetStateAction<CreateStatusColorCommand>>;
  handleCreateColor: (e: React.FormEvent) => Promise<void>;

  isPasswordRecoveryModalOpen: boolean;
  setIsPasswordRecoveryModalOpen: (open: boolean) => void;
  passwordRecoveryForm: PasswordRecoveryRequestCommand;
  setPasswordRecoveryForm: React.Dispatch<React.SetStateAction<PasswordRecoveryRequestCommand>>;
  passwordRecoveryResult: string | null;
  setPasswordRecoveryResult: (res: string | null) => void;
  handlePasswordRecovery: (e: React.FormEvent) => Promise<void>;
}

export const SystemAdminNoticeAndDocModals: React.FC<SystemAdminNoticeAndDocModalsProps> = ({
  isNoticeModalOpen,
  setIsNoticeModalOpen,
  noticeForm,
  setNoticeForm,
  handleCreateNotice,
  isTechnicalDocModalOpen,
  setIsTechnicalDocModalOpen,
  technicalDocForm,
  setTechnicalDocForm,
  handleCreateTechnicalDoc,
  isColorModalOpen,
  setIsColorModalOpen,
  colorForm,
  setColorForm,
  handleCreateColor,
  isPasswordRecoveryModalOpen,
  setIsPasswordRecoveryModalOpen,
  passwordRecoveryForm,
  setPasswordRecoveryForm,
  passwordRecoveryResult,
  handlePasswordRecovery,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  return (
    <>
      <VortexModal
        isOpen={isNoticeModalOpen}
        onClose={() => setIsNoticeModalOpen(false)}
        title="Publicar Comunicado de Inicio"
      >
        <form onSubmit={handleCreateNotice} className="space-y-4">
          <VortexValidatedInput
            label="Título del Comunicado"
            value={noticeForm.title}
            onChange={(val) => setNoticeForm({ ...noticeForm, title: val })}
            placeholder={t('Mantenimiento Programado de Red Satelital')}
            ruleType="REQUIRED"
          />
          <div>
            <label className="block text-xs font-medium mb-1">Cuerpo del Mensaje</label>
            <VortexTextarea
              size="sm"
              className="w-full min-h-[90px]"
              value={noticeForm.messageBody}
              onChange={(val) => setNoticeForm({ ...noticeForm, messageBody: val })}
              placeholder="Se informa a todo el personal operativo que..."
              required
            />
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label className="block text-xs font-medium mb-1">{t('Severidad')}</label>
              <VortexSelect
                size="sm"
                className="w-full"
                value={noticeForm.severity}
                onChange={(val) => setNoticeForm({ ...noticeForm, severity: val })}
              >
                <option value="INFORMATIVO">INFORMATIVO</option>
                <option value="ADVERTENCIA">ADVERTENCIA</option>
                <option value="URGENTE">URGENTE</option>
                <option value="CRITICO">CRÍTICO</option>
              </VortexSelect>
            </div>
            <VortexValidatedInput
              label="Días de Vigencia"
              value={noticeForm.validityDays.toString()}
              onChange={(val) => setNoticeForm({ ...noticeForm, validityDays: parseInt(val, 10) || 1 })}
              ruleType="DECIMAL"
            />
            <div>
              <label className="block text-xs font-medium mb-1">Audiencia Objetivo</label>
              <VortexSelect
                size="sm"
                className="w-full"
                value={noticeForm.targetAudience}
                onChange={(val) => setNoticeForm({ ...noticeForm, targetAudience: val })}
              >
                <option value="TODOS_LOS_USUARIOS">TODOS_LOS_USUARIOS</option>
                <option value="OPERADORES_Y_TRAFICO">OPERADORES_Y_TRAFICO</option>
                <option value="ADMINISTRATIVOS">ADMINISTRATIVOS</option>
                <option value="GERENCIA">GERENCIA</option>
              </VortexSelect>
            </div>
          </div>
          <div className="pt-2">
            <VortexCheckbox
              checked={noticeForm.requiresAcknowledgment}
              onChange={(checked) => setNoticeForm({ ...noticeForm, requiresAcknowledgment: checked })}
              label="Requiere Confirmación Obligatoria de Lectura"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsNoticeModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Publicar Aviso
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isTechnicalDocModalOpen}
        onClose={() => setIsTechnicalDocModalOpen(false)}
        title="Registrar Ficha Técnica de Módulo"
      >
        <form onSubmit={handleCreateTechnicalDoc} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código del Módulo"
              value={technicalDocForm.moduleCode}
              onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, moduleCode: val })}
              placeholder="MOD-FLEET"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Versión"
              value={technicalDocForm.versionNumber}
              onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, versionNumber: val })}
              placeholder="2.1.0"
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Título de la Documentación"
            value={technicalDocForm.documentTitle}
            onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, documentTitle: val })}
            placeholder={t('Arquitectura de Telemetría Satelital y CAN Bus')}
            ruleType="REQUIRED"
          />
          <div>
            <label className="block text-xs font-medium mb-1">Resumen Funcional</label>
            <VortexTextarea
              size="sm"
              className="w-full min-h-[60px]"
              value={technicalDocForm.documentSummary}
              onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, documentSummary: val })}
              placeholder={t('Detalle de funcionamiento y reglas...')}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1">Notas de Arquitectura y Patrones</label>
            <VortexTextarea
              size="sm"
              className="w-full min-h-[60px]"
              value={technicalDocForm.technicalArchitectureNotes}
              onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, technicalArchitectureNotes: val })}
              placeholder="Clean Architecture, CQRS handlers, Dapper read models..."
            />
          </div>
          <VortexValidatedInput
            label="Stored Procedures / Endpoints Clave"
            value={technicalDocForm.primaryStoredProceduresList}
            onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, primaryStoredProceduresList: val })}
            placeholder={t('Ej: ModuloSeguridad, ReporteLog')}
          />
          <VortexValidatedInput
            label="Ingeniero / Arquitecto Autor"
            value={technicalDocForm.authorEngineer}
            onChange={(val) => setTechnicalDocForm({ ...technicalDocForm, authorEngineer: val })}
            placeholder="Ingeniería Vortex"
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsTechnicalDocModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Documentación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isColorModalOpen}
        onClose={() => setIsColorModalOpen(false)}
        title={t('Definir Estatus y Paleta de Color')}
      >
        <form onSubmit={handleCreateColor} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium mb-1">Categoría de Contexto</label>
              <VortexSelect
                size="sm"
                className="w-full"
                value={colorForm.contextCategory}
                onChange={(val) => setColorForm({ ...colorForm, contextCategory: val })}
              >
                <option value="EXPEDIENTES">EXPEDIENTES</option>
                <option value="FACTURACION">FACTURACION</option>
                <option value="VIAJES">VIAJES</option>
                <option value="MANTENIMIENTO">MANTENIMIENTO</option>
                <option value="COMPRAS">COMPRAS</option>
              </VortexSelect>
            </div>
            <VortexValidatedInput
              label="Código de Estatus"
              value={colorForm.statusCode}
              onChange={(val) => setColorForm({ ...colorForm, statusCode: val })}
              placeholder="EN_PROCESO_AUDITORIA"
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Etiqueta Visible"
            value={colorForm.statusLabel}
            onChange={(val) => setColorForm({ ...colorForm, statusLabel: val })}
            placeholder={t('En Proceso de Auditoría')}
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código Hexadecimal Color"
              value={colorForm.hexColorCode}
              onChange={(val) => setColorForm({ ...colorForm, hexColorCode: val })}
              placeholder={tokens.accentSecondary}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Código Hexadecimal Fondo"
              value={colorForm.hexBackgroundCode}
              onChange={(val) => setColorForm({ ...colorForm, hexBackgroundCode: val })}
              placeholder={tokens.semanticCryoBg}
              ruleType="REQUIRED"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsColorModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Color
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isPasswordRecoveryModalOpen}
        onClose={() => setIsPasswordRecoveryModalOpen(false)}
        title="Recuperación y Restablecimiento Seguro de Contraseña"
      >
        <form onSubmit={handlePasswordRecovery} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Generación auditada de token de recuperación temporal de acceso. El evento queda asentado en la bitácora de seguridad del sistema.
          </p>
          <VortexValidatedInput
            label="Nombre de Usuario"
            value={passwordRecoveryForm.username}
            onChange={(val) => setPasswordRecoveryForm({ ...passwordRecoveryForm, username: val })}
            placeholder="usuario.operativo"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Correo Electrónico Registrado"
            value={passwordRecoveryForm.email}
            onChange={(val) => setPasswordRecoveryForm({ ...passwordRecoveryForm, email: val })}
            placeholder="usuario@vortex.mx"
            ruleType="REQUIRED"
          />
          {passwordRecoveryResult && (
            <div className="p-3 rounded bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-xs text-[var(--vtx-semanticOkText)]">
              {passwordRecoveryResult}
            </div>
          )}
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsPasswordRecoveryModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Generar Token de Recuperación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
