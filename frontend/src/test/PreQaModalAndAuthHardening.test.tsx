import React, { useState } from 'react';
import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, fireEvent, waitFor, within } from '@testing-library/react';

vi.unmock('../contexts/AuthContext');

import { VortexModal as CoreVortexModal } from '../components/vortex/core/VortexModal';
import { VortexModal as LegacyVortexModal } from '../components/vortex/VortexModal';
import { LookupPickerModal } from '../components/modular/lookup/LookupPickerModal';
import { AuthProvider, useAuth } from '../contexts/AuthContext';

describe('Pre-QA Modal Portals, Layering & AuthContext Hardening', () => {
  beforeEach(() => {
    window.localStorage.clear();
    window.history.replaceState({}, '', '/');
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('VortexModal (core and wrapper) renders via createPortal in document.body with role="dialog" and inline errorMessage', () => {
    const onClearError = vi.fn();
    const { container } = render(
      <div data-testid="trapped-parent" style={{ transform: 'translateZ(0)' }}>
        <CoreVortexModal
          isOpen={true}
          onClose={vi.fn()}
          title="Orden de Asignación"
          errorMessage="El RFC del operador es obligatorio"
          onClearError={onClearError}
        >
          <div>Contenido del formulario</div>
        </CoreVortexModal>
        <LegacyVortexModal
          isOpen={true}
          onClose={vi.fn()}
          title="Modal Wrapper"
          errorMessage="Error de validación en wrapper"
        >
          <div>Contenido wrapper</div>
        </LegacyVortexModal>
      </div>
    );

    const parent = screen.getByTestId('trapped-parent');
    expect(within(parent).queryByRole('dialog')).toBeNull();

    const dialogs = screen.getAllByRole('dialog');
    expect(dialogs).toHaveLength(2);
    dialogs.forEach((dlg) => {
      expect(dlg).toHaveAttribute('aria-modal', 'true');
      expect(document.body.contains(dlg)).toBe(true);
    });

    expect(screen.getByText('El RFC del operador es obligatorio')).toBeInTheDocument();
    expect(screen.getByText('Error de validación en wrapper')).toBeInTheDocument();

    const dismissBtn = screen.getByRole('button', { name: /cerrar error|dismiss error/i });
    fireEvent.click(dismissBtn);
    expect(onClearError).toHaveBeenCalledTimes(1);
    expect(container.querySelector('[role="dialog"]')).toBeNull();
  });

  it('LookupPickerModal opened inside an active VortexModal gets a strictly higher monotonic zIndex', () => {
    const NestedModalHarness: React.FC = () => {
      const [pickerOpen, setPickerOpen] = useState(false);
      return (
        <CoreVortexModal isOpen={true} onClose={vi.fn()} title="Formulario Padre">
          <button type="button" onClick={() => setPickerOpen(true)}>
            Abrir Selector
          </button>
          <LookupPickerModal
            isOpen={pickerOpen}
            lookupKey="unidades-tracto"
            metadata={null}
            items={[{ id: '101', code: 'TR-101', description: 'Tractocamión Kenworth', additionalData: {} }]}
            selectedItem={null}
            searchTerm=""
            onSearchChange={vi.fn()}
            isLoading={false}
            error={null}
            onSelect={vi.fn()}
            onClose={() => setPickerOpen(false)}
            canView={true}
          />
        </CoreVortexModal>
      );
    };

    render(
      <AuthProvider>
        <NestedModalHarness />
      </AuthProvider>
    );
    const parentDialog = screen.getByRole('dialog');
    const parentOverlay = parentDialog.parentElement as HTMLElement;
    const parentZ = Number(parentOverlay.style.zIndex);
    expect(parentZ).toBeGreaterThanOrEqual(60);

    fireEvent.click(screen.getByRole('button', { name: /abrir selector/i }));

    const dialogs = screen.getAllByRole('dialog');
    expect(dialogs).toHaveLength(2);
    const pickerDialog = dialogs[1];
    const pickerOverlay = pickerDialog.parentElement as HTMLElement;
    const pickerZ = Number(pickerOverlay.style.zIndex);

    expect(pickerZ).toBeGreaterThan(parentZ);
    expect(screen.getByText('Tractocamión Kenworth')).toBeInTheDocument();
  });

  it('AuthContext clean logout revokes cookie/token, clears storage hints, and removes ?screen= query param', async () => {
    const fetchCalls: Array<{ url: string; method: string; credentials?: RequestCredentials; body?: string }> = [];

    vi.spyOn(globalThis, 'fetch').mockImplementation(async (input, init) => {
      const url = typeof input === 'string' ? input : input instanceof URL ? input.toString() : input.url;
      fetchCalls.push({
        url,
        method: init?.method || 'GET',
        credentials: init?.credentials,
        body: typeof init?.body === 'string' ? init.body : undefined,
      });

      if (url.endsWith('/api/v1/auth/login')) {
        return new Response(
          JSON.stringify({
            accessToken: 'at-qa-123',
            refreshToken: 'rt-qa-456',
            refreshStrategy: 'dual',
            expiresIn: 900,
            tokenType: 'Bearer',
            user: {
              id: 7,
              username: 'qa.tester',
              email: 'qa@vortex.local',
              fullName: 'QA Tester',
              activeCompanyId: 2,
              isSuperAdmin: false,
              roles: ['OPERATOR'],
            },
          }),
          { status: 200, headers: { 'Content-Type': 'application/json' } }
        );
      }

      if (url.endsWith('/api/v1/auth/me')) {
        return new Response(
          JSON.stringify({
            user: {
              id: 7,
              username: 'qa.tester',
              email: 'qa@vortex.local',
              fullName: 'QA Tester',
              activeCompanyId: 2,
              isSuperAdmin: false,
              roles: ['OPERATOR'],
            },
            activeCompany: { id: 2, name: 'Vortex Norte' },
            availableCompanies: [{ id: 2, name: 'Vortex Norte' }],
            permissions: {},
          }),
          { status: 200, headers: { 'Content-Type': 'application/json' } }
        );
      }

      if (url.endsWith('/api/v1/auth/logout')) {
        return new Response(JSON.stringify({ message: 'Logged out' }), {
          status: 200,
          headers: { 'Content-Type': 'application/json' },
        });
      }

      return new Response(JSON.stringify({}), { status: 200 });
    });

    const AuthProbe: React.FC = () => {
      const { isAuthenticated, activeCompanyId, user, login, logout } = useAuth();
      return (
        <div>
          <span data-testid="auth-state">{isAuthenticated ? 'AUTH' : 'ANON'}</span>
          <span data-testid="company-state">{activeCompanyId}</span>
          <span data-testid="user-state">{user?.username || 'none'}</span>
          <button type="button" onClick={() => login('qa.tester', 'QaPass2026!', 2)}>
            DoLogin
          </button>
          <button type="button" onClick={() => logout()}>
            DoLogout
          </button>
        </div>
      );
    };

    window.history.replaceState({}, '', '/?screen=Fleet.AssignmentOrderBrowser&view=detail');

    render(
      <AuthProvider>
        <AuthProbe />
      </AuthProvider>
    );

    fireEvent.click(screen.getByRole('button', { name: 'DoLogin' }));

    await waitFor(() => {
      expect(screen.getByTestId('auth-state')).toHaveTextContent('AUTH');
      expect(screen.getByTestId('company-state')).toHaveTextContent('2');
      expect(screen.getByTestId('user-state')).toHaveTextContent('qa.tester');
    });

    expect(window.localStorage.getItem('vtx_refresh_token')).toBe('rt-qa-456');
    expect(window.localStorage.getItem('vtx_cookie_session_hint')).toBe('1');

    fireEvent.click(screen.getByRole('button', { name: 'DoLogout' }));

    await waitFor(() => {
      expect(screen.getByTestId('auth-state')).toHaveTextContent('ANON');
      expect(screen.getByTestId('company-state')).toHaveTextContent('0');
      expect(screen.getByTestId('user-state')).toHaveTextContent('none');
    });

    expect(window.localStorage.getItem('vtx_refresh_token')).toBeNull();
    expect(window.localStorage.getItem('vtx_cookie_session_hint')).toBeNull();
    expect(window.location.search).toBe('');

    const logoutCall = fetchCalls.find((c) => c.url.endsWith('/api/v1/auth/logout'));
    expect(logoutCall).toBeDefined();
    expect(logoutCall?.credentials).toBe('include');
    expect(logoutCall?.body).toContain('rt-qa-456');
  });
});
