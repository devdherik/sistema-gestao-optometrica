# Próxima versão do Sistema de Gestão Optométrica

Este documento reúne as mudanças acordadas para a próxima versão e as decisões que ainda estão em aberto. O escopo entregue no MVP está registrado em [Requisitos da v1](requisitos-v1.md).

## Atendimentos

### Histórico geral de atendimentos

- A aba **Atendimentos** exibe os 10 atendimentos mais recentes por data da consulta e mantém o botão **Novo atendimento** para abrir o fluxo atual de seleção do paciente.
- Quando houver mais de 10 resultados, o rodapé permite navegar entre páginas de até 10 registros.
- A busca por período aceita **Data inicial** e **Data final**, incluindo os dois dias. É possível informar apenas um dos limites. Se a data final for anterior à inicial, a tela solicita a correção.
- O filtro de origem oferece **Todas as origens**, **Particular** e as **óticas cadastradas**. Ele pode ser combinado com o período.
- Os filtros consideram todo o histórico. Aplicar ou limpar os filtros volta à primeira página. Se não houver resultados, a tela informa isso.

**Em aberto.** Definir o layout final da tabela e as ações disponíveis em cada linha.

### Seleção de paciente para novo atendimento

- O campo de busca permite pesquisar pacientes apenas pelo nome e apresenta a orientação **Buscar paciente por nome**.
- A busca segue o padrão da aba **Pacientes**, com um botão de lupa integrado ao campo. A pesquisa é executada ao clicar na lupa ou pressionar **Enter**.
- A restrição ao nome vale para o fluxo de **Novo atendimento**. Na aba **Pacientes**, a busca continua disponível por nome ou telefone.

### Anamnese e queixa principal

- **Relato do paciente.** Campo de texto livre no topo da seção. Pode ser usado sozinho ou junto com as queixas selecionadas.
- **Já fez exame de vista?** Se o paciente tiver uma consulta anterior registrada no sistema, **Sim** vem marcado. Caso contrário, **Sim** e **Não** começam desmarcados.
- **Data da última consulta.** Campo opcional, inicialmente vazio, para registrar a data relatada pelo paciente, inclusive quando a consulta ocorreu com outro profissional. Se o paciente não souber a data, o campo pode ficar em branco.
- **Última consulta registrada.** Se houver uma consulta anterior no sistema, mostrar abaixo do campo de data o texto “Última consulta registrada com você: DD/MM/AAAA”, usando a data do atendimento anterior mais recente. Sem histórico, o texto fica oculto. A data do sistema é exibida apenas como referência e não preenche o campo de relato.
- **Queixas e motivo da consulta.** Permitir selecionar várias opções, com **Outro** e um campo para especificar. A lista provisória pode incluir dificuldade para enxergar de longe ou de perto, cefaleia, tontura, dor ocular, prurido, lacrimejamento e fotofobia.
- **Antecedentes.** Mostrar os grupos **Pessoais** e **Familiares** lado a lado, com seleção múltipla. Prever campos de detalhe para **Cirurgia nos olhos** nos antecedentes pessoais e **Outro** nos dois grupos. As opções da imagem de referência podem servir de ponto de partida.
- **Acuidade visual sem correção (S/C).** Após os antecedentes, incluir uma tabela com uma linha por olho (OD e OE) e duas colunas de medição. Para longe, usar Snellen com prefixo `20/`. Para perto, usar Jaeger com prefixo `J`. Os quatro campos são independentes e podem ficar em branco. No histórico, campos vazios aparecem como **Não informado**.

As listas de queixas e antecedentes podem ser ajustadas com a optometrista durante o uso. Podemos começar o desenvolvimento com as opções provisórias.

### Refração ocular e histórico da consulta

- A tabela de refração fica em um bloco separado. Os campos existentes de acuidade visual passam a ser identificados como **AV longe C/C** e **AV perto C/C**, pois registram a acuidade visual com correção.
- O histórico mostra o relato, as informações sobre exame anterior, as opções marcadas, seus detalhes e as medições de acuidade visual, identificando os valores **S/C** e **C/C**.
