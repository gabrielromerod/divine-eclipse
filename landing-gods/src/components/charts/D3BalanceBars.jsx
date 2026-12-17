import { useEffect, useRef } from 'react';
import * as d3 from 'd3';

const WIDTH = 360;
const HEIGHT = 170;
const MARGIN = { top: 6, right: 70, bottom: 6, left: 78 };
const INNER_W = WIDTH - MARGIN.left - MARGIN.right;
const INNER_H = HEIGHT - MARGIN.top - MARGIN.bottom;

/**
 * Barras horizontales del saldo de cada jugador, animadas con transiciones D3.
 * `data`: [{ id, label, value (USD), color, active }]
 */
export default function D3BalanceBars({ data, minMax = 8 }) {
  const svgRef = useRef(null);

  useEffect(() => {
    const svg = d3.select(svgRef.current).attr('viewBox', `0 0 ${WIDTH} ${HEIGHT}`);
    const x = d3.scaleLinear().domain([0, Math.max(minMax, d3.max(data, (d) => d.value))]).range([0, INNER_W]);
    const y = d3.scaleBand().domain(data.map((d) => d.id)).range([0, INNER_H]).padding(0.28);
    const rowY = (d) => y(d.id) + y.bandwidth() / 2;

    const root = svg
      .selectAll('g.root')
      .data([null])
      .join('g')
      .attr('class', 'root')
      .attr('transform', `translate(${MARGIN.left},${MARGIN.top})`);

    root
      .selectAll('text.name')
      .data(data, (d) => d.id)
      .join('text')
      .attr('class', 'name')
      .attr('x', -10)
      .attr('y', rowY)
      .attr('dy', '0.35em')
      .attr('text-anchor', 'end')
      .attr('fill', (d) => (d.id === 'you' ? '#FACC15' : '#CBD5E1'))
      .attr('font-size', 12)
      .attr('font-weight', (d) => (d.id === 'you' ? 700 : 400))
      .text((d) => d.label);

    root
      .selectAll('rect.track')
      .data(data, (d) => d.id)
      .join('rect')
      .attr('class', 'track')
      .attr('y', (d) => y(d.id))
      .attr('height', y.bandwidth())
      .attr('width', INNER_W)
      .attr('rx', 4)
      .attr('fill', '#0B0E14');

    root
      .selectAll('rect.bar')
      .data(data, (d) => d.id)
      .join((enter) => enter.append('rect').attr('class', 'bar').attr('width', 0))
      .attr('y', (d) => y(d.id))
      .attr('height', y.bandwidth())
      .attr('rx', 4)
      .attr('fill', (d) => (d.active ? d.color : '#334155'))
      .transition()
      .duration(400)
      .attr('width', (d) => x(d.value));

    root
      .selectAll('text.value')
      .data(data, (d) => d.id)
      .join((enter) => enter.append('text').attr('class', 'value').attr('x', 6))
      .attr('y', rowY)
      .attr('dy', '0.35em')
      .attr('font-size', 12)
      .attr('font-family', 'JetBrains Mono, monospace')
      .attr('fill', (d) => (d.active ? '#F8FAFC' : '#EF4444'))
      .text((d) => (d.active ? `$${d.value.toFixed(2)}` : 'SE FUE'))
      .transition()
      .duration(400)
      .attr('x', (d) => x(d.value) + 6);
  }, [data, minMax]);

  return <svg ref={svgRef} className="w-full h-auto" role="img" aria-label="Saldo de cada jugador en la partida" />;
}
