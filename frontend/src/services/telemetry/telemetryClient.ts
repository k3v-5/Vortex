/**
 * Enterprise Frontend Telemetry & Incident Reporting Client.
 * Buffers and debounces events before sending batches to /api/v1/telemetry/frontend-events.
 * Provides resilient, non-blocking telemetry ingestion without crashing UI or causing error storms.
 */

export interface FrontendEvent {
  eventType: string;
  componentName: string;
  screenKey?: string;
  details?: string;
  timestampUtc?: string;
}

export interface IncidentReport {
  incidentKey?: string;
  title: string;
  errorType: string;
  stackTrace: string;
  route?: string;
  statusCode?: number;
  metadata?: Record<string, string>;
}

class TelemetryClient {
  private buffer: FrontendEvent[] = [];
  private flushTimer: ReturnType<typeof setTimeout> | null = null;
  private readonly debounceMs = 2000;
  private readonly maxBufferSize = 25;
  private isFlushing = false;

  constructor() {
    if (typeof window !== 'undefined') {
      window.addEventListener('beforeunload', () => {
        this.flushNowSync();
      });
    }
  }

  /**
   * Enqueues an event for debounced batch delivery.
   */
  public recordEvent(event: Omit<FrontendEvent, 'timestampUtc'> & { timestampUtc?: string }): void {
    const fullEvent: FrontendEvent = {
      ...event,
      timestampUtc: event.timestampUtc || new Date().toISOString(),
    };

    this.buffer.push(fullEvent);

    if (this.buffer.length >= this.maxBufferSize) {
      void this.flush();
    } else {
      this.scheduleFlush();
    }
  }

  /**
   * Helper to quickly record an application or API error.
   */
  public recordError(
    componentName: string,
    error: Error | string,
    details?: string,
    screenKey?: string
  ): void {
    const errorMessage = typeof error === 'string' ? error : error.message;
    const errorStack = typeof error === 'string' ? '' : error.stack || '';

    this.recordEvent({
      eventType: 'frontend_error',
      componentName,
      screenKey,
      details: JSON.stringify({
        message: errorMessage,
        stack: errorStack.slice(0, 500),
        extra: details,
      }),
    });
  }

  /**
   * Immediately dispatches an unhandled React error boundary incident to the backend.
   */
  public async reportIncident(incident: IncidentReport): Promise<{ success: boolean; incidentKey?: string }> {
    try {
      const response = await fetch('/api/v1/telemetry/report-incident', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Accept: 'application/json',
        },
        body: JSON.stringify(incident),
      });

      if (!response.ok) {
        return { success: false };
      }

      const data = await response.json();
      return { success: true, incidentKey: data.incidentKey };
    } catch {
      // Telemetry must never propagate exceptions to the user
      return { success: false };
    }
  }

  /**
   * Schedules a debounced flush.
   */
  private scheduleFlush(): void {
    if (this.flushTimer !== null) {
      return;
    }

    this.flushTimer = setTimeout(() => {
      this.flushTimer = null;
      void this.flush();
    }, this.debounceMs);
  }

  /**
   * Flushes current buffered events to the backend.
   */
  public async flush(): Promise<void> {
    if (this.isFlushing || this.buffer.length === 0) {
      return;
    }

    this.isFlushing = true;
    const batch = this.buffer.splice(0, this.maxBufferSize);

    try {
      await fetch('/api/v1/telemetry/frontend-events', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Accept: 'application/json',
        },
        body: JSON.stringify({ events: batch }),
      });
    } catch {
      // Non-blocking: fail quietly to prevent error loops
    } finally {
      this.isFlushing = false;
      if (this.buffer.length > 0) {
        this.scheduleFlush();
      }
    }
  }

  /**
   * Synchronous send on page unload using navigator.sendBeacon where available.
   */
  private flushNowSync(): void {
    if (this.buffer.length === 0) {
      return;
    }

    const batch = this.buffer.splice(0, this.maxBufferSize);
    const payload = JSON.stringify({ events: batch });

    if (typeof navigator !== 'undefined' && typeof navigator.sendBeacon === 'function') {
      const blob = new Blob([payload], { type: 'application/json' });
      navigator.sendBeacon('/api/v1/telemetry/frontend-events', blob);
    }
  }
}

export const telemetryClient = new TelemetryClient();
