import { useEffect, useRef } from 'react';
import * as d3 from 'd3';

const SIZE = 320;
const OUTER = 150;
const INNER = 94;

/**
 * Dona del reparto del pozo. `slices`: [{ key, color, percent }]. `activeKey` resalta una porción
 * (por hover o selección). El centro muestra el pozo total.
 */
export default function D3PotDonut({ slices, activeKey, onSelect, centerValue, centerLabel }) {
  const svgRef = useRef(null);
  const onSelectRef = useRef(onSelect);

  useEffect(() => {
    onSelectRef.current = onSelect;
  }, [onSelect]);

  useEffect(() => {
    const svg = d3.select(svgRef.current).attr('viewBox', `0 0 ${SIZE} ${SIZE}`);
    const root = svg.selectAll('g.root').data([null]).join('g').attr('class', 'root').attr('transform', `translate(${SIZE / 2},${SIZE / 2})`);
    const pie = d3.pie().sort(null).padAngle(0.025).value((d) => d.percent);
    const arc = d3.arc().innerRadius(INNER).cornerRadius(5);

    root
      .selectAll('path.slice')
      .data(pie(slices), (d) => d.data.key)
      .join('path')
      .attr('class', 'slice')
      .attr('fill', (d) => d.data.color)
      .attr('cursor', 'pointer')
      .attr('tabindex', 0)
      .attr('role', 'button')
      .attr('aria-label', (d) => `${d.data.label ?? d.data.key}: ${d.data.percent}%`)
      .on('mouseenter focus', (_, d) => onSelectRef.current?.(d.data.key))
      .on('click', (_, d) => onSelectRef.current?.(d.data.key))
      .transition()
      .duration(250)
      .attr('opacity', (d) => (activeKey && d.data.key !== activeKey ? 0.4 : 1))
      .attrTween('d', function tween(d) {
        const outer = d.data.key === activeKey ? OUTER + 10 : OUTER;
        const interpolate = d3.interpolate(this.__outer ?? OUTER, outer);
        this.__outer = outer;
        return (t) => arc.outerRadius(interpolate(t))(d);
      });

    root
      .selectAll('text.center-value')
      .data([centerValue])
      .join('text')
      .attr('class', 'center-value')
      .attr('text-anchor', 'middle')
      .attr('dy', '-0.1em')
      .attr('fill', '#F8FAFC')
      .attr('font-size', 34)
      .attr('font-weight', 700)
      .attr('font-family', 'JetBrains Mono, monospace')
      .text((d) => d);
    root
      .selectAll('text.center-label')
      .data([centerLabel])
      .join('text')
      .attr('class', 'center-label')
      .attr('text-anchor', 'middle')
      .attr('dy', '1.9em')
      .attr('fill', '#94A3B8')
      .attr('font-size', 12)
      .text((d) => d);
  }, [slices, activeKey, centerValue, centerLabel]);

  return <svg ref={svgRef} className="w-full max-w-[340px] h-auto mx-auto" role="group" aria-label="Reparto del pozo" />;
}
