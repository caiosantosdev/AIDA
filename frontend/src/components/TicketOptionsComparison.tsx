import { useState } from 'react';
import { Button, Typography } from '@mui/material';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import ChromeReaderModeIcon from '@mui/icons-material/ChromeReaderMode';
import { optionLetter } from '../utils/optionLetter';
import TicketOptionPreviewModal from './TicketOptionPreviewModal';
import {
  ComparisonContainer,
  OptionsGrid,
  OptionCard,
  OptionHeader,
  OptionFooter,
  OptionFileName,
  OptionEditor,
} from './TicketOptionsComparison.styles';

interface TicketOptionsComparisonProps {
  tickets: string[];
  onChoose: (markdown: string, index: number) => void;
  loading?: boolean;
}

const TicketOptionsComparison = ({
  tickets,
  onChoose,
  loading = false,
}: TicketOptionsComparisonProps) => {
  const [editedTickets, setEditedTickets] = useState<string[]>([...tickets]);
  const [previewIndex, setPreviewIndex] = useState<number | null>(null);

  const handleEdit = (index: number, value: string) => {
    setEditedTickets((prev) => {
      const next = [...prev];
      next[index] = value;
      return next;
    });
  };

  return (
    <ComparisonContainer>
      <OptionsGrid>
        {tickets.map((_, index) => {
          const letter = optionLetter(index);
          return (
            <OptionCard key={index} elevation={0} data-testid={`ticket-option-${letter}`}>
              <OptionHeader>
                <OptionFileName variant="caption">
                  {`ticket-opcao-${letter.toLowerCase()}.md`}
                </OptionFileName>
                <Typography variant="caption" color="textSecondary">
                  {`Opção ${letter} — edite livremente antes de escolher`}
                </Typography>
              </OptionHeader>

              <OptionEditor
                fullWidth
                multiline
                minRows={22}
                maxRows={30}
                value={editedTickets[index]}
                onChange={(e) => handleEdit(index, e.target.value)}
                slotProps={{ htmlInput: { 'aria-label': `Opção ${letter}` } }}
              />

              <OptionFooter>
                <Button
                  variant="contained"
                  color="primary"
                  size="large"
                  disabled={loading}
                  startIcon={<ChromeReaderModeIcon />}
                  onClick={() => setPreviewIndex(index)}
                  data-testid={`preview-option-${letter.toLowerCase()}`}
                >
                  Preview
                </Button>
                <Button
                  variant="contained"
                  color="success"
                  size="large"
                  disabled={loading || !editedTickets[index]?.trim()}
                  startIcon={<CheckCircleIcon />}
                  onClick={() => onChoose(editedTickets[index], index)}
                >
                  {`Escolher Opção ${letter}`}
                </Button>
              </OptionFooter>
            </OptionCard>
          );
        })}
      </OptionsGrid>

      {previewIndex !== null && (
        <TicketOptionPreviewModal
          open={previewIndex !== null}
          letter={optionLetter(previewIndex)}
          markdown={editedTickets[previewIndex] ?? ''}
          onChange={(val) => handleEdit(previewIndex, val)}
          onClose={() => setPreviewIndex(null)}
          onChoose={(markdown) => onChoose(markdown, previewIndex)}
          loading={loading}
        />
      )}
    </ComparisonContainer>
  );
};

export default TicketOptionsComparison;
