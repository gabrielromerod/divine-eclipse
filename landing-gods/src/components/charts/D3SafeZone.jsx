import { useEffect, useRef } from 'react';
import * as d3 from 'd3';
import { SAFE_ZONE } from '../../data/gameData';
import { zoneAt } from '../../utils/zone';

const WIDTH = 460;
const HEIGHT = 230;
const MARGIN = { top: 22, right: 16, bottom: 34, left: 44 };
const INNER_W = WIDTH - MARGIN.left - MARGIN.right;
const INNER_H = HEIGHT - MARGIN.top - MARGIN.bottom;
const X = d3.scaleLinear().domain([5, 15]).range([0, INNER_W]);
const Y = d3.scaleLinear().domain([0, 120]).range([INNER_H, 0]);

function drawStatic(svgEl) {
  const svg = d3.select(svgEl).attr('viewBox', `0 0 ${WIDTH} ${HEIGHT}`);
  svg.selectAll('*').remove();
  const g = svg.append('g').attr('transform', `translate(${MARGIN.left},${MARGIN.top})`);

  g.append('g')
    .attr('opacity', 0.12)
    .call(d3.axisLeft(Y).ticks(4).tickSize(-INNER_W).tickFormat(''))
    .call((a) => a.select('.domain').remove());
  g.append('g')
    .attr('transform', `translate(0,${INNER_H})`)
    .attr('color', '#94A3B8')
    .call(d3.axisBottom(X).tickValues([5, 7, 9, 11, 13, 15]).tickFormat((d) => `${d}'`));
  g.append('g').attr('color', '#94A3B8').call(d3.axisLeft(Y).ticks(4).tickFormat((d) => `${d} m`));

  g.append('path')
    .datum(SAFE_ZONE)
    .attr('fill', 'rgba(234,179,8,0.14)')
    .attr('d', d3.area().x((d) => X(d.minute)).y0(INNER_H).y1((d) => Y(d.radius)));
  g.append('path')
    .datum(SAFE_ZONE)
    .attr('fill', 'none')
    .attr('stroke', '#EAB308')
    .attr('stroke-width', 3)
    .attr('d', d3.line().x((d) => X(d.minute)).y((d) => Y(d.radius)));

  const points = g.selectAll('g.pt').data(SAFE_ZONE).join('g').attr('class', 'pt').attr('transform', (d) => `translate(${X(d.minute)},${Y(d.radius)})`);
  points.append('circle').attr('r', 4).attr('fill', '#EAB308').attr('stroke', '#090B0E').attr('stroke-width', 2);
  points
    .append('text')
    .attr('y', -10)
    .attr('text-anchor', 'middle')
    .attr('fill', '#FCA5A5')
    .attr('font-size', 10)
    .attr('font-family', 'JetBrains Mono, monospace')
    .text((d) => `${d.damage}%/s`);

  g.append('text').attr('x', 0).attr('y', -8).attr('fill', '#94A3B8').attr('font-size', 10).text('Radio de la zona segura · daño fuera de ella (% de vida máx.)');

  const cursor = g.append('g').attr('class', 'cursor').style('display', 'none');
  cursor.append('line').attr('y1', 0).attr('y2', INNER_H).attr('stroke', '#14F195').attr('stroke-dasharray', '3,3');
  cursor.append('circle').attr('r', 6).attr('fill', '#14F195').attr('stroke', '#090B0E').attr('stroke-width', 2);
}

/** Radio de la zona segura por minuto. El cursor sigue el minuto elegido en el deslizador. */
export default function D3SafeZone({ minute }) {
  const svgRef = useRef(null);

  useEffect(() => {
    const el = svgRef.current;
    drawStatic(el);
    return () => d3.select(el).selectAll('*').remove();
  }, []);

  useEffect(() => {
    const cursor = d3.select(svgRef.current).select('.cursor');
    const zone = zoneAt(minute);
    if (!zone) {
      cursor.style('display', 'none');
      return;
    }
    cursor.style('display', null);
    cursor.select('line').attr('x1', X(minute)).attr('x2', X(minute));
    cursor.select('circle').attr('cx', X(minute)).attr('cy', Y(zone.radius));
  }, [minute]);

  return <svg ref={svgRef} className="w-full h-auto" role="img" aria-label="Radio de la zona segura según el minuto de la partida" />;
}
