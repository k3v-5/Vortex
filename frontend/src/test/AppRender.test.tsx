import { describe, it, expect } from 'vitest';
import { render } from '@testing-library/react';
import { App } from '../App';

describe('App Root Render Test', () => {
  it('renders without crashing', async () => {
    try {
      const { container } = render(<App />);
      console.log('App root rendered HTML:', container.innerHTML.slice(0, 300));
      expect(container).toBeInTheDocument();
    } catch (err) {
      console.error('App render crashed with error:', err);
      throw err;
    }
  });
});
