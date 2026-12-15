window.complianceGraph = (() => {
    let graph, observer;
    function destroy() { if (observer) { observer.disconnect(); observer = null; } if (graph) { graph.destroy(); graph = null; } }
    return {
        render(data, filter, dotnet) {
            destroy();
            const container = document.getElementById("graph");
            if (!container) return;
            const nodes = data.nodes.filter(n => !filter || n.entityType === filter || n.entityType === "Research Subject");
            const ids = new Set(nodes.map(n => n.id));
            const elements = [
                ...nodes.map(n => ({ data: { id: n.id, label: n.label, type: n.entityType } })),
                ...data.edges.filter(e => ids.has(e.sourceId) && ids.has(e.targetId)).map(e => ({ data: { id: e.id, source: e.sourceId, target: e.targetId, label: e.label } }))
            ];
            graph = cytoscape({
                container, elements,
                style: [
                    { selector: "node", style: { "label": "data(label)", "text-wrap": "wrap", "text-max-width": "130px", "text-valign": "bottom", "text-margin-y": 8, "font-size": 11, "color": "#edf4ff", "background-color": "#70cce4", "width": 36, "height": 36, "border-width": 5, "border-color": "#233c50" } },
                    { selector: 'node[type = "Research Subject"]', style: { "background-color": "#3679aa", "width": 55, "height": 55 } },
                    { selector: 'node[type = "Notice"]', style: { "background-color": "#8877bc" } },
                    { selector: 'node[type = "Guidance"], node[type = "FAQ"]', style: { "background-color": "#63a99c" } },
                    { selector: "node:selected", style: { "border-color": "#edf4ff", "border-width": 4 } },
                    { selector: "edge", style: { "width": 1.5, "line-color": "#526a83", "target-arrow-color": "#526a83", "target-arrow-shape": "triangle", "curve-style": "bezier", "label": "data(label)", "font-size": 10, "color": "#a5b9d0", "text-background-color": "#101d2c", "text-background-opacity": 1, "text-background-padding": 3 } }
                ],
                layout: { name: "cose", animate: false, padding: 70 },
                minZoom: 0.3, maxZoom: 3
            });
            graph.on("tap", "node", event => dotnet.invokeMethodAsync("SelectNode", event.target.id()));
            observer = new ResizeObserver(() => { if (graph) { graph.resize(); graph.fit(undefined, 45); } });
            observer.observe(container);
        },
        relayout() { if (graph) graph.layout({ name: "cose", animate: false, padding: 70 }).run(); },
        fullscreen() { document.querySelector(".graph-panel")?.requestFullscreen(); },
        exportPng() {
            if (!graph) return;
            const link = document.createElement("a");
            link.href = graph.png({ full: true, bg: "#101d2c", scale: 2 });
            link.download = "knowledge-graph.png";
            link.click();
        },
        destroy
    };
})();
